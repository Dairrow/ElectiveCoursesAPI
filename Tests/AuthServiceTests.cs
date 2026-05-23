using ElectiveCourses.Data.Entities;
using ElectiveCourses.DTOs.Auth;
using ElectiveCourses.Services.Helpers;
using ElectiveCourses.Services.Implementations;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using FluentAssertions;

namespace ElectiveCourses.UnitTests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _mockUserManager;
        private readonly JwtTokenGenerator _tokenGenerator;
        private readonly Mock<ILogger<AuthService>> _mockLogger;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                Mock.Of<IUserStore<ApplicationUser>>(), null, null, null, null, null, null, null, null);
            var inMemorySettings = new Dictionary<string, string> {
                {"Jwt:Key", "ThisIsASecretKeyForTestingThatIsLongEnough"},
                {"Jwt:Issuer", "TestIssuer"},
                {"Jwt:Audience", "TestAudience"},
                {"Jwt:DurationInMinutes", "60"}
            };
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings!)
                .Build();
            _tokenGenerator = new JwtTokenGenerator(configuration);
            _mockLogger = new Mock<ILogger<AuthService>>();

            _authService = new AuthService(_mockUserManager.Object, _tokenGenerator, _mockLogger.Object);
        }

        [Fact]
        public async Task RegisterAsync_NewUser_ReturnsToken()
        {
            _mockUserManager.Setup(um => um.FindByEmailAsync(It.IsAny<string>())).ReturnsAsync((ApplicationUser?)null);
            _mockUserManager.Setup(um => um.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);
            _mockUserManager.Setup(um => um.AddToRoleAsync(It.IsAny<ApplicationUser>(), "Admin"))
                .ReturnsAsync(IdentityResult.Success);

            var dto = new RegisterRequestDto
            {
                Username = "testuser",
                Email = "test@test.com",
                Password = "Qwerty123!",
                FullName = "Test User"
            };

            var result = await _authService.RegisterAsync(dto);

            result.Should().NotBeNull();
            result.Token.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task RegisterAsync_DuplicateEmail_ThrowsInvalidOperationException()
        {
            _mockUserManager.Setup(um => um.FindByEmailAsync("existing@test.com"))
                .ReturnsAsync(new ApplicationUser { Email = "existing@test.com" });

            var dto = new RegisterRequestDto
            {
                Username = "any",
                Email = "existing@test.com",
                Password = "Qwerty123!"
            };

            Func<Task> act = async () => await _authService.RegisterAsync(dto);
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*уже существует*");
        }

        [Fact]
        public async Task LoginAsync_ValidCredentials_ReturnsToken()
        {
            var user = new ApplicationUser { Id = Guid.NewGuid(), Email = "user@test.com", FullName = "User" };
            _mockUserManager.Setup(um => um.FindByEmailAsync("user@test.com")).ReturnsAsync(user);
            _mockUserManager.Setup(um => um.CheckPasswordAsync(user, "password")).ReturnsAsync(true);
            _mockUserManager.Setup(um => um.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin" });

            var dto = new LoginRequestDto { Email = "user@test.com", Password = "password" };
            var result = await _authService.LoginAsync(dto);

            result.Token.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task LoginAsync_InvalidPassword_ThrowsUnauthorizedAccessException()
        {
            var user = new ApplicationUser { Email = "user@test.com" };
            _mockUserManager.Setup(um => um.FindByEmailAsync("user@test.com")).ReturnsAsync(user);
            _mockUserManager.Setup(um => um.CheckPasswordAsync(user, "wrong")).ReturnsAsync(false);

            Func<Task> act = async () => await _authService.LoginAsync(new LoginRequestDto
            {
                Email = "user@test.com",
                Password = "wrong"
            });
            await act.Should().ThrowAsync<UnauthorizedAccessException>();
        }
    }
}
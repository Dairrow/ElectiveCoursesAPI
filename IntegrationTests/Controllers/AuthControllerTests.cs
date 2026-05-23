public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private HttpClient _client;

    public AuthControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    public async Task InitializeAsync()
    {
        _client = _factory.CreateClient();
        await _factory.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Register_ValidData_ReturnsOkWithToken()
    {
        var dto = new RegisterRequestDto
        {
            Username = "newuser",
            Email = "new@university.com",
            Password = "Secure123!",
            FullName = "New User"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/register", dto);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponseDto>();
        tokenResponse!.Token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsBadRequest()
    {
        var dto = new RegisterRequestDto
        {
            Username = "user1",
            Email = "duplicate@university.com",
            Password = "Secure123!",
            FullName = "User One"
        };
        await _client.PostAsJsonAsync("/api/auth/register", dto);

        var dto2 = new RegisterRequestDto
        {
            Username = "user2",
            Email = "duplicate@university.com",
            Password = "Secure456!",
            FullName = "User Two"
        };
        var response = await _client.PostAsJsonAsync("/api/auth/register", dto2);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("уже существует");
    }

    [Fact]
    public async Task Register_ShortPassword_ReturnsBadRequest()
    {
        var dto = new RegisterRequestDto
        {
            Username = "weakuser",
            Email = "weak@university.com",
            Password = "12345",
            FullName = "Weak"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/register", dto);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Password");
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOkWithToken()
    {
        var dto = new LoginRequestDto
        {
            Email = "admin@courses.com",
            Password = "Admin123!"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", dto);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponseDto>();
        tokenResponse!.Token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_InvalidPassword_ReturnsUnauthorized()
    {
        var dto = new LoginRequestDto
        {
            Email = "admin@courses.com",
            Password = "WrongPassword"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", dto);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_NonexistentEmail_ReturnsUnauthorized()
    {
        var dto = new LoginRequestDto
        {
            Email = "noone@university.com",
            Password = "SomePassword"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", dto);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
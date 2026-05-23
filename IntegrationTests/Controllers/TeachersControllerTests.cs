using ElectiveCourses.DTOs.Teachers;
using Microsoft.AspNetCore.Identity;

public class TeachersControllerTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private HttpClient _adminClient;

    public TeachersControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    public async Task InitializeAsync()
    {
        _adminClient = _factory.CreateAuthorizedClient("admin@courses.com", "Admin123!");
        await _factory.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task GetAll_ReturnsOkAndList()
    {
        var response = await _adminClient.GetAsync("/api/teachers");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var teachers = await response.Content.ReadFromJsonAsync<IEnumerable<TeacherDto>>();
        teachers.Should().NotBeNullOrEmpty();
        teachers.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetById_NonExistingTeacher_ReturnsNotFound()
    {
        var response = await _adminClient.GetAsync("/api/teachers/999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Update_NonExistingTeacher_ReturnsNotFound()
    {
        var updateDto = new UpdateTeacherDto
        {
            FacultyId = 1,
            AcademicDegree = "Магистр"
        };
        var response = await _adminClient.PutAsJsonAsync("/api/teachers/999", updateDto);
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_NonExistingTeacher_ReturnsNotFound()
    {
        var response = await _adminClient.DeleteAsync("/api/teachers/999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Unauthorized_Access_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/teachers");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
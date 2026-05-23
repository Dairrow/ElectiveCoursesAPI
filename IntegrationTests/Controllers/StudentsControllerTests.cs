using ElectiveCourses.DTOs.Students;
using Microsoft.AspNetCore.Identity;

public class StudentsControllerTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private HttpClient _adminClient;

    public StudentsControllerTests(CustomWebApplicationFactory factory)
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
        var response = await _adminClient.GetAsync("/api/students");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var students = await response.Content.ReadFromJsonAsync<IEnumerable<StudentDto>>();
        students.Should().NotBeNullOrEmpty();
        students.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetById_NonExistingStudent_ReturnsNotFound()
    {
        var response = await _adminClient.GetAsync("/api/students/999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    [Fact]
    public async Task Update_NonExistingStudent_ReturnsNotFound()
    {
        var updateDto = new UpdateStudentDto
        {
            FacultyId = 1,
            Group = "Б99-000"
        };
        var response = await _adminClient.PutAsJsonAsync("/api/students/999", updateDto);
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_NonExistingStudent_ReturnsNotFound()
    {
        var response = await _adminClient.DeleteAsync("/api/students/999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Unauthorized_Access_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/students");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
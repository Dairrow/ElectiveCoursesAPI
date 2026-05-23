using ElectiveCourses.DTOs.Enrollments;

public class EnrollmentsControllerTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private HttpClient _adminClient;

    public EnrollmentsControllerTests(CustomWebApplicationFactory factory)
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
    public async Task GetById_NonExisting_ReturnsNotFound()
    {
        var response = await _adminClient.GetAsync("/api/enrollments/999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateStatus_InvalidStatus_ReturnsBadRequest()
    {
        var dto = new UpdateEnrollmentStatusDto { Status = "InvalidStatus" };
        var response = await _adminClient.PatchAsJsonAsync("/api/enrollments/1/status", dto);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateStatus_NonExisting_ReturnsNotFound()
    {
        var dto = new UpdateEnrollmentStatusDto { Status = "Enrolled" };
        var response = await _adminClient.PatchAsJsonAsync("/api/enrollments/999/status", dto);
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_NonExisting_ReturnsNotFound()
    {
        var response = await _adminClient.DeleteAsync("/api/enrollments/999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Unauthorized_Access_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/enrollments/1");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
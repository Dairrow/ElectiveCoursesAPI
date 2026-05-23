using ElectiveCourses.DTOs.Schedules;

public class SchedulesControllerTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private HttpClient _adminClient;

    public SchedulesControllerTests(CustomWebApplicationFactory factory)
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
    public async Task GetByCourseId_NoSchedules_ReturnsEmptyList()
    {
        var response = await _adminClient.GetAsync("/api/schedules/by-course/3");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var schedules = await response.Content.ReadFromJsonAsync<IEnumerable<ScheduleDto>>();
        schedules.Should().BeEmpty();
    }

    [Fact]
    public async Task Update_NonExistingSchedule_ReturnsNotFound()
    {
        var updateDto = new UpdateScheduleDto
        {
            DayOfWeek = 1,
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(10, 0, 0)
        };
        var response = await _adminClient.PutAsJsonAsync("/api/schedules/999", updateDto);
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_NonExistingSchedule_ReturnsNotFound()
    {
        var response = await _adminClient.DeleteAsync("/api/schedules/999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Unauthorized_Access_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/schedules/by-course/1");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
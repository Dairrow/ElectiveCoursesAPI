using ElectiveCourses.DTOs.Faculties;

public class FacultiesControllerTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private HttpClient _adminClient;

    public FacultiesControllerTests(CustomWebApplicationFactory factory)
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
        var response = await _adminClient.GetAsync("/api/faculties");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var faculties = await response.Content.ReadFromJsonAsync<IEnumerable<FacultyDto>>();
        faculties.Should().NotBeNullOrEmpty();
        faculties.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetById_NonExistingFaculty_ReturnsNotFound()
    {
        var response = await _adminClient.GetAsync("/api/faculties/999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_ValidDto_ReturnsCreated()
    {
        var dto = new CreateFacultyDto
        {
            Name = "Физический факультет",
            Description = "ФизФак"
        };

        var response = await _adminClient.PostAsJsonAsync("/api/faculties", dto);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<FacultyDto>();
        created!.Name.Should().Be("Физический факультет");
        created.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Create_InvalidDto_ReturnsBadRequest()
    {
        var dto = new CreateFacultyDto();
        var response = await _adminClient.PostAsJsonAsync("/api/faculties", dto);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Update_NonExistingFaculty_ReturnsNotFound()
    {
        var updateDto = new UpdateFacultyDto
        {
            Name = "Не важно",
            Description = "Не важно"
        };
        var response = await _adminClient.PutAsJsonAsync("/api/faculties/999", updateDto);
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_ExistingFaculty_ReturnsNoContent()
    {
        var createDto = new CreateFacultyDto { Name = "Временный факультет" };
        var createResp = await _adminClient.PostAsJsonAsync("/api/faculties", createDto);
        var created = await createResp.Content.ReadFromJsonAsync<FacultyDto>();

        var deleteResp = await _adminClient.DeleteAsync($"/api/faculties/{created!.Id}");
        deleteResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResp = await _adminClient.GetAsync($"/api/faculties/{created.Id}");
        getResp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_NonExistingFaculty_ReturnsNotFound()
    {
        var response = await _adminClient.DeleteAsync("/api/faculties/999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Unauthorized_Access_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/faculties");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
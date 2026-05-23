using ElectiveCourses.DTOs.Categories;

public class CategoriesControllerTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private HttpClient _adminClient;

    public CategoriesControllerTests(CustomWebApplicationFactory factory)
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
        var response = await _adminClient.GetAsync("/api/categories");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var categories = await response.Content.ReadFromJsonAsync<IEnumerable<CategoryDto>>();
        categories.Should().NotBeNullOrEmpty();
        categories.Should().HaveCount(4);
    }

    [Fact]
    public async Task GetById_NonExistingCategory_ReturnsNotFound()
    {
        var response = await _adminClient.GetAsync("/api/categories/999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_ValidDto_ReturnsCreated()
    {
        var dto = new CreateCategoryDto { Name = "Кибербезопасность" };

        var response = await _adminClient.PostAsJsonAsync("/api/categories", dto);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CategoryDto>();
        created!.Name.Should().Be("Кибербезопасность");
    }

    [Fact]
    public async Task Create_InvalidDto_ReturnsBadRequest()
    {
        var dto = new CreateCategoryDto();
        var response = await _adminClient.PostAsJsonAsync("/api/categories", dto);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Update_NonExistingCategory_ReturnsNotFound()
    {
        var updateDto = new UpdateCategoryDto { Name = "Не важно" };
        var response = await _adminClient.PutAsJsonAsync("/api/categories/999", updateDto);
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_ExistingCategory_ReturnsNoContent()
    {
        var createDto = new CreateCategoryDto { Name = "Временная" };
        var createResp = await _adminClient.PostAsJsonAsync("/api/categories", createDto);
        var created = await createResp.Content.ReadFromJsonAsync<CategoryDto>();

        var deleteResp = await _adminClient.DeleteAsync($"/api/categories/{created!.Id}");
        deleteResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResp = await _adminClient.GetAsync($"/api/categories/{created.Id}");
        getResp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_NonExistingCategory_ReturnsNotFound()
    {
        var response = await _adminClient.DeleteAsync("/api/categories/999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Unauthorized_Access_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/categories");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
using System.Net.Http.Headers;
using ElectiveCourses.DTOs.Common;
using Microsoft.AspNetCore.Http;

public class CoursesControllerTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private HttpClient _adminClient;

    public CoursesControllerTests(CustomWebApplicationFactory factory)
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
        var response = await _adminClient.GetAsync("/api/courses");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var courses = await response.Content.ReadFromJsonAsync<IEnumerable<CourseListDto>>();
        courses.Should().NotBeNullOrEmpty();
        courses.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetById_NonExistingCourse_ReturnsNotFound()
    {
        var response = await _adminClient.GetAsync("/api/courses/999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_NonExistingCourse_ReturnsNotFound()
    {
        var response = await _adminClient.DeleteAsync("/api/courses/9999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetPaged_WithSearch_ReturnsFiltered()
    {
        var response = await _adminClient.GetAsync(
            "/api/courses/paged?search=C%23&page=1&pageSize=5");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var paged = await response.Content.ReadFromJsonAsync<PagedResponse<CourseListDto>>();
        paged!.Items.Should().Contain(c => c.Title.Contains("C#"));
    }

    [Fact]
    public async Task GetPaged_WithCategoryFilter_ReturnsOnlyThatCategory()
    {
        var response = await _adminClient.GetAsync(
            "/api/courses/paged?categoryId=1&page=1&pageSize=10");
        var paged = await response.Content.ReadFromJsonAsync<PagedResponse<CourseListDto>>();
        paged!.Items.Should().OnlyContain(c => c.CategoryName == "Программирование");
    }

    [Fact]
    public async Task Unauthorized_Access_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/courses");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
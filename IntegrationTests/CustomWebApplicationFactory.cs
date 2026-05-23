using Npgsql;
using Respawn;
using Respawn.Graph;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("test_elective_courses")
        .WithUsername("testuser")
        .WithPassword("testpass")
        .WithPortBinding(5432, true)
        .Build();

    private Respawner? _respawner;

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await _dbContainer.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor != null) services.Remove(descriptor);

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(_dbContainer.GetConnectionString()));

            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();

            var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
            seeder.SeedAsync().GetAwaiter().GetResult();
        });
    }

    public async Task ResetDatabaseAsync()
    {
        // Ленивая инициализация Respawner, когда база уже существует
        if (_respawner == null)
        {
            using var connection = new NpgsqlConnection(_dbContainer.GetConnectionString());
            await connection.OpenAsync();

            _respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
            {
                SchemasToInclude = new[] { "public" },
                DbAdapter = DbAdapter.Postgres
            });
        }

        // Сброс данных
        using var resetConnection = new NpgsqlConnection(_dbContainer.GetConnectionString());
        await resetConnection.OpenAsync();
        await _respawner.ResetAsync(resetConnection);

        // Повторное заполнение тестовыми данными
        using var scope = Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
        await seeder.SeedAsync();
    }

    public HttpClient CreateAuthorizedClient(string email = "admin@courses.com", string password = "Admin123!")
    {
        var client = CreateClient();
        var loginDto = new LoginRequestDto { Email = email, Password = password };
        var response = client.PostAsJsonAsync("/api/auth/login", loginDto).Result;
        response.EnsureSuccessStatusCode();
        var tokenResponse = response.Content.ReadFromJsonAsync<TokenResponseDto>().Result;
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenResponse!.Token);
        return client;
    }
}
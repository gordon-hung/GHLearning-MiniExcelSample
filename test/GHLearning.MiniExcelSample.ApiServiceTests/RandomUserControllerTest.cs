using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MiniExcelLibs;
using Microsoft.AspNetCore.Hosting;

namespace GHLearning.MiniExcelSample.ApiServiceTests;

public sealed class RandomUserControllerTest : IDisposable
{
	private readonly IsolatedAppFactory _factory = new();
	private readonly HttpClient _client;

	public RandomUserControllerTest() => _client = _factory.CreateClient();

	public void Dispose()
	{
		_client.Dispose();
		_factory.Dispose();
	}

	[Fact]
	public async Task Query_Returns_Users_From_Random_User_Api()
	{
		var users = await _client.GetFromJsonAsync<JsonElement[]>("/api/randomuser?results=3");

		var user = Assert.Single(users!);
		Assert.Equal("tester", user.GetProperty("username").GetString());
		Assert.Equal("test.user@example.com", user.GetProperty("email").GetString());
		Assert.Equal("https://randomuser.invalid/api?results=3", Assert.Single(_factory.Api.Requests).AbsoluteUri);
	}

	[Fact]
	public async Task Export_Returns_Workbook_Filled_From_Template()
	{
		using var response = await _client.GetAsync("/api/randomuser/export?results=1");

		response.EnsureSuccessStatusCode();
		Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", response.Content.Headers.ContentType?.MediaType);
		Assert.Matches(@"^RandomUser_\d+\.xlsx$", response.Content.Headers.ContentDisposition?.FileName);
		using var workbook = new MemoryStream(await response.Content.ReadAsByteArrayAsync());
		var cells = workbook.Query().SelectMany(row => ((IDictionary<string, object?>)row).Values).Select(x => x?.ToString()).ToArray();
		Assert.Contains("tester", cells);
		Assert.Contains("test.user@example.com", cells);
	}

	[Fact]
	public async Task Healthz_Reports_Random_User_Api_Failure()
	{
		_factory.Api.StatusCode = HttpStatusCode.InternalServerError;

		using var live = await _client.GetAsync("/live");
		using var health = await _client.GetAsync("/healthz");

		Assert.Equal(HttpStatusCode.OK, live.StatusCode);
		Assert.Equal(HttpStatusCode.ServiceUnavailable, health.StatusCode);
	}

	[Theory]
	[InlineData("/healthz")]
	[InlineData("/api/info")]
	[InlineData("/openapi/v1.json")]
	public async Task Endpoint_Responds(string path)
	{
		using var response = await _client.GetAsync(path);

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
	}

	[Fact]
	public async Task OpenApi_Is_Hidden_Outside_Development()
	{
		using var factory = new IsolatedAppFactory("Production");
		using var client = factory.CreateClient();

		using var response = await client.GetAsync("/openapi/v1.json");

		Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
	}

	[Fact]
	public async Task Info_Does_Not_Expose_Connection_Strings()
	{
		using var factory = new IsolatedAppFactory();
		using var client = factory.WithWebHostBuilder(x => x.UseSetting("ConnectionStrings:Sample", "secret")).CreateClient();

		var info = await client.GetStringAsync("/api/info");

		Assert.DoesNotContain("connectionStrings", info, StringComparison.OrdinalIgnoreCase);
	}
}

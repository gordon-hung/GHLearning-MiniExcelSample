using System.Collections.Concurrent;
using System.Net;
using System.Text;
using GHLearning.MiniExcelSample.ApiService.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace GHLearning.MiniExcelSample.ApiServiceTests;

/// <summary>
/// Hosts the real startup pipeline in memory. Every outgoing HTTP call is answered by <see cref="RandomUserApi"/>.
/// </summary>
public sealed class IsolatedAppFactory(string environment = "Development") : WebApplicationFactory<RandomUserController>
{
	public RandomUserApi Api { get; } = new();

	protected override void ConfigureWebHost(IWebHostBuilder builder)
		=> builder
			.UseEnvironment(environment)
			.UseSetting("RandomUserApi", "https://randomuser.invalid/")
			.ConfigureTestServices(services => services.AddHttpClient("RandomUserApi").ConfigurePrimaryHttpMessageHandler(() => Api));

	public sealed class RandomUserApi : HttpMessageHandler
	{
		public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;

		public ConcurrentQueue<Uri> Requests { get; } = new();

		// The factory shares this handler between clients, so it must survive their disposal.
		protected override void Dispose(bool disposing) { }

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			Requests.Enqueue(request.RequestUri!);
			return Task.FromResult(new HttpResponseMessage(StatusCode)
			{
				RequestMessage = request,
				Content = new StringContent(Body, Encoding.UTF8, "application/json")
			});
		}

		private const string Body = """
			{
				"results": [
					{
						"gender": "male",
						"name": { "title": "Mr", "first": "Test", "last": "User" },
						"location": {
							"street": { "number": 1, "name": "Street" },
							"city": "City", "state": "State", "country": "Country", "postcode": "AB1 2CD",
							"coordinates": { "latitude": "1.0", "longitude": "2.0" },
							"timezone": { "offset": "+8:00", "description": "Taipei" }
						},
						"email": "test.user@example.com",
						"login": { "uuid": "1", "username": "tester", "password": "p", "salt": "s", "md5": "m", "sha1": "1", "sha256": "2" },
						"dob": { "date": "1990-01-02T03:04:05Z", "age": 36 },
						"registered": { "date": "2020-02-03T04:05:06Z", "age": 6 },
						"phone": "1", "cell": "2",
						"id": { "name": "ID", "value": "3" },
						"picture": { "large": "l", "medium": "m", "thumbnail": "t" },
						"nat": "TW"
					}
				],
				"info": { "seed": "seed", "results": 1, "page": 1, "version": "1.4" }
			}
			""";
	}
}

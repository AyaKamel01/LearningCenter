using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace LearningCenter.Tests;

public class TeachersApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public TeachersApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_ValidTeacher_Returns201AndCanBeFetched()
    {
        // Act: نعمل مدرس جديد
        var createResponse = await _client.PostAsJsonAsync("/api/Teachers", new { fullName = "Mr. Ali" });

        // Assert: الحجز اتعمل
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var body = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var id = body.GetProperty("id").GetInt32();

        // Act: نجيبه بالـ id
        var getResponse = await _client.GetAsync($"/api/Teachers/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Get_MissingTeacher_Returns404()
    {
        var response = await _client.GetAsync("/api/Teachers/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_EmptyBody_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/Teachers", new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
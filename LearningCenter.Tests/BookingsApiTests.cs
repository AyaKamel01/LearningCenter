using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace LearningCenter.Tests;

public class BookingsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public BookingsApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    // بيعمل أي عنصر جديد ويرجّع الـ id بتاعه
    private async Task<int> CreateAsync(string url, object body)
    {
        var response = await _client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("id").GetInt32();
    }

    // بيجهز مدرس + مادة + مجموعة + طالب، ويرجّع id المجموعة والطالب
    private async Task<(int groupId, int studentId)> SetupAsync()
    {
        var teacherId = await CreateAsync("/api/Teachers", new { fullName = "Mr. Ali" });
        var subjectId = await CreateAsync("/api/Subjects", new { name = "Math" });
        var groupId = await CreateAsync("/api/Groups", new { name = "Group A", teacherId, subjectId });
        var studentId = await CreateAsync("/api/Students", new { fullName = "Ahmed" });

        return (groupId, studentId);
    }

    [Fact]
    public async Task Post_ValidBooking_Returns201WithPendingStatus()
    {
        var (groupId, studentId) = await SetupAsync();

        var response = await _client.PostAsJsonAsync("/api/Bookings", new { studentId, groupId });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Pending", body.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Post_DuplicateBooking_Returns409()
    {
        var (groupId, studentId) = await SetupAsync();

        await _client.PostAsJsonAsync("/api/Bookings", new { studentId, groupId });
        var second = await _client.PostAsJsonAsync("/api/Bookings", new { studentId, groupId });

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Post_MissingStudent_Returns400()
    {
        var (groupId, _) = await SetupAsync();

        var response = await _client.PostAsJsonAsync("/api/Bookings", new { studentId = 999, groupId });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetSeats_AfterOneBooking_Returns29AvailableSeats()
    {
        var (groupId, studentId) = await SetupAsync();

        await _client.PostAsJsonAsync("/api/Bookings", new { studentId, groupId });

        var response = await _client.GetAsync($"/api/Bookings/group/{groupId}/seats");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(29, body.GetProperty("availableSeats").GetInt32());
    }
}
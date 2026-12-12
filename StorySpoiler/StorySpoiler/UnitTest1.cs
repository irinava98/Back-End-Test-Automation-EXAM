using RestSharp;
using RestSharp.Authenticators;
using StorySpoiler.DTO;
using System.Net;
using System.Text.Json;

namespace StorySpoiler
{
   public class Tests
   {
      private const string BaseUrl = "http://144.91.123.158:100";
      private const string UserName = "irina";
      private const string Password = "irina123123";
      private static RestClient client;
      private static string? storyId;


      [OneTimeSetUp]
      public async Task Authenticate()
      {
         var loginClient = new RestClient(BaseUrl);
         var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
         loginRequest.AddJsonBody(new
         {
            username = UserName,
            password = Password,
         });
         RestResponse loginResponse = await loginClient.ExecuteAsync(loginRequest);

         Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Authentication failed");
         Assert.That(loginResponse.Content, Is.Not.Null.And.Not.Empty, "Authentication response data is null or empty");

         JsonDocument document = JsonDocument.Parse(loginResponse.Content);
         string token = document.RootElement.GetProperty("accessToken").GetString()!;

         Assert.That(token, Is.Not.Null.And.Not.Empty, "Access token is null or empty");


         client = new RestClient(new RestClientOptions(BaseUrl)
         {
            Authenticator = new JwtAuthenticator(token)
         });
      }
      [OneTimeTearDown]
      public void DisposeClient()
      {
         client.Dispose();
      }

      [Test, Order(1)]
      public async Task CreateStory_WithRequeriedFields_ShouldSucceded()
      {
         RestRequest request = new RestRequest("/api/Story/Create", Method.Post);

         request.AddJsonBody(new StoryDTO
         {
            Title = "Test Story Title",
            Description = "Test Story Description",
            Url = ""
         });

         RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

         Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), response.Content);
         Assert.That(response.Data?.StoryId, Is.Not.Null.And.Not.Empty, "Story ID is null or empty");
         Assert.That(response.Data?.Msg, Is.EqualTo("Successfully created!"));

         storyId = response.Data?.StoryId;
      }

      [Test, Order(2)]
      public async Task EditTheCreatedStory_ShouldSucceed()
      {
         RestRequest request = new RestRequest("/api/Story/Edit/{storyId}", Method.Put);
         request.AddUrlSegment("storyId", storyId);
         request.AddJsonBody(new StoryDTO
         {
            Title = "Edited Test Story Title",
            Description = "Edited Test Story Description",
            Url = ""
         });

         RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

         Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
         Assert.That(response.Data!.Msg, Is.EqualTo("Successfully edited"));
      }

      [Test, Order(3)]
      public async Task GetAllStories_ShouldReturnNonEmptyArray()
      {
         RestRequest request = new RestRequest("/api/Story/All", Method.Get);

         RestResponse<ApiResponseDTO[]> response = await client.ExecuteAsync<ApiResponseDTO[]>(request);

         Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);

         JsonDocument document = JsonDocument.Parse(response.Content!);
         JsonElement stories = document.RootElement;

         Assert.That(stories.ValueKind, Is.EqualTo(JsonValueKind.Array));
         Assert.That(stories.GetArrayLength(), Is.GreaterThan(0));
      }

      [Test, Order(4)]
      public async Task DeleteTheCreatedStory_ShouldSucceed()
      {
         RestRequest request = new RestRequest("/api/Story/Delete/{storyId}", Method.Delete);
         request.AddUrlSegment("storyId", storyId);

         RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

         Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
         Assert.That(response.Data!.Msg, Is.EqualTo("Deleted successfully!"));
      }

      [Test, Order(5)]
      public async Task CreateStory_WithoutRequiredFields_ShouldReturnBadRequest()
      {
         RestRequest request = new RestRequest("/api/Story/Create", Method.Post);
         request.AddJsonBody(new StoryDTO
         {
            Title = "",
            Description = "",
            Url = ""
         });

         RestResponse response = await client.ExecuteAsync(request);

         Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
      }

      [Test, Order(6)]
      public async Task EditNonExistingStory_ShouldReturnNotFound()
      {
         RestRequest request = new RestRequest("/api/Story/Edit/{storyId}", Method.Put);
         request.AddUrlSegment("storyId", "8888");
         request.AddJsonBody(new StoryDTO
         {
            Title = "Non-existing story",
            Description = "This story does not exist.",
            Url = ""
         });

         RestResponse response = await client.ExecuteAsync(request);

         Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), response.Content);
         Assert.That(response.Content, Does.Contain("No spoilers..."));
      }

      [Test, Order(7)]
      public async Task DeleteNonExistingStory_ShouldReturnBadRequest()
      {
         RestRequest request = new RestRequest("/api/Story/Delete/{storyId}", Method.Delete);
         request.AddUrlSegment("storyId", "8888");

         RestResponse response = await client.ExecuteAsync(request);

         Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
         Assert.That(response.Content, Does.Contain("Unable to delete this story spoiler!"));
      }
   }
}

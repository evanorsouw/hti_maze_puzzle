using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Maze;

public class MazeApiClient : IMazeApi, IDisposable
{
   private readonly HttpClient _httpClient;
   public static readonly JsonSerializerOptions JsonOptions = new()
   {
      PropertyNameCaseInsensitive = true,
      Converters = { new JsonStringEnumConverter() }
   };

   public MazeApiClient(string apiKey)
   {
      _httpClient = new HttpClient
      {
         BaseAddress = new Uri("https://maze.kluster.htiprojects.nl")
      };
      _httpClient.DefaultRequestHeaders.Add("Authorization", apiKey);
   }

   // Player Management

   public async Task<PlayerInfo> RegisterPlayerAsync(string name)
   {
      var response = await _httpClient.PostAsync($"/api/player/register?name={Uri.EscapeDataString(name)}", null);
      response.EnsureSuccessStatusCode();
      return await response.Content.ReadFromJsonAsync<PlayerInfo>(JsonOptions)
          ?? throw new InvalidOperationException("Failed to deserialize PlayerInfo");
   }

   public async Task<PlayerInfo> GetPlayerAsync()
   {
      return await _httpClient.GetFromJsonAsync<PlayerInfo>("/api/player", JsonOptions)
          ?? throw new InvalidOperationException("Failed to deserialize PlayerInfo");
   }

   public async Task ForgetPlayerAsync()
   {
      var response = await _httpClient.DeleteAsync("/api/player/forget");
      response.EnsureSuccessStatusCode();
   }

   // Maze Selection

   public async Task<MazeInfo[]> GetAllMazesAsync()
   {
      return await _httpClient.GetFromJsonAsync<MazeInfo[]>("/api/mazes/all", JsonOptions)
          ?? throw new InvalidOperationException("Failed to deserialize MazeInfo[]");
   }

   public async Task<PossibleActionsAndCurrentScore> EnterMazeAsync(string mazeName)
   {
      var response = await _httpClient.PostAsync($"/api/mazes/enter?mazeName={Uri.EscapeDataString(mazeName)}", null);
      response.EnsureSuccessStatusCode();
      return await response.Content.ReadFromJsonAsync<PossibleActionsAndCurrentScore>(JsonOptions)
          ?? throw new InvalidOperationException("Failed to deserialize PossibleActionsAndCurrentScore");
   }

   // Maze Navigation

   public async Task<PossibleActionsAndCurrentScore> GetPossibleActionsAsync()
   {
      return await _httpClient.GetFromJsonAsync<PossibleActionsAndCurrentScore>("/api/maze/possibleActions", JsonOptions)
          ?? throw new InvalidOperationException("Failed to deserialize PossibleActionsAndCurrentScore");
   }

   public async Task<PossibleActionsAndCurrentScore> MoveAsync(Direction direction)
   {
      var response = await _httpClient.PostAsync($"/api/maze/move?direction={direction}", null);
      response.EnsureSuccessStatusCode();
      return await response.Content.ReadFromJsonAsync<PossibleActionsAndCurrentScore>(JsonOptions)
          ?? throw new InvalidOperationException("Failed to deserialize PossibleActionsAndCurrentScore");
   }

   public async Task<PossibleActionsAndCurrentScore> TagTileAsync(int tagValue)
   {
      var response = await _httpClient.PostAsync($"/api/maze/tag?tagValue={tagValue}", null);
      response.EnsureSuccessStatusCode();
      return await response.Content.ReadFromJsonAsync<PossibleActionsAndCurrentScore>(JsonOptions)
          ?? throw new InvalidOperationException("Failed to deserialize PossibleActionsAndCurrentScore");
   }

   public async Task<PossibleActionsAndCurrentScore> CollectScoreAsync()
   {
      var response = await _httpClient.PostAsync("/api/maze/collectScore", null);
      response.EnsureSuccessStatusCode();
      return await response.Content.ReadFromJsonAsync<PossibleActionsAndCurrentScore>(JsonOptions)
          ?? throw new InvalidOperationException("Failed to deserialize PossibleActionsAndCurrentScore");
   }

   public async Task ExitMazeAsync()
   {
      var response = await _httpClient.PostAsync("/api/maze/exit", null);
      response.EnsureSuccessStatusCode();
   }

   public void Dispose()
   {
      _httpClient.Dispose();
   }
}

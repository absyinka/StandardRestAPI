namespace Movies.API.ExternalApi.Jokes;

public class JokesService : IJokesService
{
    private readonly IHttpClientFactory _client;

    public JokesService(IHttpClientFactory httpClient)
    {
        _client = httpClient;
    }

    public async Task<List<JokesResponseResult>?> GetRandomJokeAsync(int numberOfJokes, CancellationToken cancellationToken)
    {
        string randomJokesByNumberEndpoint = $"jokes/random/{numberOfJokes}";
        var _httpClient = _client.CreateClient("JokesAPI");
        var response = await _httpClient.GetAsync(randomJokesByNumberEndpoint, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var joke = await response.Content.ReadFromJsonAsync<List<JokesResponseResult>>(cancellationToken: cancellationToken);
        return joke;
    }
}

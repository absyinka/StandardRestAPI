namespace Movies.API.ExternalApi.Jokes;

public interface IJokesService
{
    Task<List<JokesResponseResult>?> GetRandomJokeAsync(int numberOfJokes, CancellationToken cancellationToken);
}

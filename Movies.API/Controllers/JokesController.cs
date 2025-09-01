using Microsoft.AspNetCore.Mvc;
using Movies.API.ExternalApi.Jokes;

namespace Movies.API.Controllers;

[ApiController]
public class JokesController : ControllerBase
{
    private readonly IJokesService _jokesService;

    public JokesController(IJokesService jokesService)
    {
        _jokesService = jokesService;
    }

    [HttpGet(ApiEndpoints.Jokes.GetJokes)]
    public async Task<IActionResult> GetJokesAsync([FromRoute] int noOfJokes, CancellationToken token)
    {
        var jokes = await _jokesService.GetRandomJokeAsync(noOfJokes, token);
        return Ok(jokes);
    }
}

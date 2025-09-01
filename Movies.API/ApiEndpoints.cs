namespace Movies.API;

public static class ApiEndpoints
{
    private const string _apiBasePath = "api";

    public static class Jokes
    {
        private const string _base = $"{_apiBasePath}/Jokes";
        public const string GetJokes = $"{_base}/{{noOfJokes}}"; // GET: api/Jokes/5
    }
}

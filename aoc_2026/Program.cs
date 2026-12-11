using aoc_2026;

var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.Add("Cookie", $"session={Environment.GetEnvironmentVariable("AOC_SESSION")}");

await Dec9.SolveAsync(httpClient);
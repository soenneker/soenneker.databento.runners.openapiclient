using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Soenneker.Databento.Runners.OpenApiClient.Utils;

namespace Soenneker.Databento.Runners.OpenApiClient.Tests;

public sealed class DatabentoOpenApiClientRunnerTests
{
    [Test]
    public async Task IncludesPricingAndStreamedRangeResponses()
    {
        string source = await System.IO.File.ReadAllTextAsync(System.IO.Path.Combine(System.AppContext.BaseDirectory, "databento.json"));
        JsonNode paths = DatabentoSpecification.Parse(source)["paths"]!;
        await Assert.That(paths["/metadata.get_cost"]!["get"]).IsNotNull();
        JsonNode operation = paths["/timeseries.get_range"]!["post"]!;
        await Assert.That(operation["requestBody"]!["content"]!["application/x-www-form-urlencoded"]).IsNotNull();
        await Assert.That(operation["responses"]!["200"]!["content"]!["application/octet-stream"]!["schema"]!["format"]!.GetValue<string>()).IsEqualTo("binary");
    }
}

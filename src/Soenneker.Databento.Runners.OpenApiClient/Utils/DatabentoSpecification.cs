using System.Text.Json.Nodes;

namespace Soenneker.Databento.Runners.OpenApiClient.Utils;

internal static class DatabentoSpecification
{
    public static JsonObject Parse(string source)
    {
        JsonObject document = JsonNode.Parse(source)!.AsObject();
        // A raw data download can be DBN, compressed data, CSV or JSON Lines.
        if (document["paths"]?["/timeseries.get_range"]?["post"] == null || document["paths"]?["/metadata.get_cost"]?["get"] == null)
            throw new System.IO.InvalidDataException("Expected the Databento historical HTTP API.");
        return document;
    }
}

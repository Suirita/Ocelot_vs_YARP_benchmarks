using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Ocelot.Multiplexer;
using Ocelot.Middleware;

public class SimpleAggregator : IDefinedAggregator
{
    public async Task<DownstreamResponse> Aggregate(List<HttpContext> responses)
    {
        var downstream = responses.Select(x => x.Items.DownstreamResponse()).ToArray();

        var a = downstream.Length > 0 && downstream[0]?.Content != null
            ? await downstream[0].Content.ReadAsStringAsync()
            : null;

        var b = downstream.Length > 1 && downstream[1]?.Content != null
            ? await downstream[1].Content.ReadAsStringAsync()
            : null;

        var result = new
        {
            Service = "Gateway",
            Message = "Aggregated data from A and B from Ocelot",
            A = a,
            B = b,
            Timestamp = DateTime.UtcNow
        };

        var content = new StringContent(JsonSerializer.Serialize(result), Encoding.UTF8, "application/json");

        return new DownstreamResponse(
            content,
            HttpStatusCode.OK,
            new List<Header>(),
            "OK");
    }
}

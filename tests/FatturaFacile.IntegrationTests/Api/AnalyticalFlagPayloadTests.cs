// <copyright file="AnalyticalFlagPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using FatturaFacile.Api.AnalyticalAccounting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class AnalyticalFlagPayloadTests
{
    [Theory]
    [InlineData("""{ "force": true }""", true)]
    [InlineData("""{ "force": "1" }""", true)]
    [InlineData("""{ "force": 1 }""", true)]
    [InlineData("""{ "force": 2 }""", false)]
    [InlineData("""{ "force": false }""", false)]
    [InlineData("""{ "other": true }""", false)]
    [InlineData("""[]""", false)]
    [InlineData("""{""", false)]
    public async Task Flag_ReadsTheBodyWhenTheQueryHasNone(string body, bool expected) =>
        Assert.Equal(expected, await AnalyticalPayload.FlagAsync(Request(body), "force", CancellationToken.None));

    [Fact]
    public async Task Flag_ReadsTheQueryFirstAndNothingWithoutAJsonBody()
    {
        var fromQuery = Request("""{ "force": false }""");
        fromQuery.Query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { ["force"] = "1" });
        var untyped = Request("""{ "force": true }""");
        untyped.ContentType = null;
        var empty = Request(string.Empty);
        empty.ContentLength = 0;

        Assert.True(await AnalyticalPayload.FlagAsync(fromQuery, "force", CancellationToken.None));
        Assert.False(await AnalyticalPayload.FlagAsync(untyped, "force", CancellationToken.None));
        Assert.False(await AnalyticalPayload.FlagAsync(empty, "force", CancellationToken.None));
    }

    [Fact]
    public async Task Body_IsUndefinedUnlessItIsJson()
    {
        var untyped = Request("{}");
        untyped.ContentType = "text/plain";
        var empty = Request(string.Empty);
        empty.ContentLength = 0;

        var body = await AnalyticalPayload.BodyAsync(Request("{}"), CancellationToken.None);

        Assert.Equal(JsonValueKind.Object, body.ValueKind);
        Assert.Equal(JsonValueKind.Undefined, (await AnalyticalPayload.BodyAsync(Request("{"), CancellationToken.None)).ValueKind);
        Assert.Equal(JsonValueKind.Undefined, (await AnalyticalPayload.BodyAsync(untyped, CancellationToken.None)).ValueKind);
        Assert.Equal(JsonValueKind.Undefined, (await AnalyticalPayload.BodyAsync(empty, CancellationToken.None)).ValueKind);
    }

    [Fact]
    public void Filter_TreatsBlankValuesAsAbsent()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { ["center_type"] = "cost", ["category"] = " " });

        var filter = AnalyticalPayload.Filter(query);

        Assert.Equal(("cost", null, null), (filter.CenterType, filter.Category, filter.IsActive));
    }

    private static HttpRequest Request(string body)
    {
        var context = new DefaultHttpContext();
        context.Request.ContentType = "application/json";
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(body));
        return context.Request;
    }
}

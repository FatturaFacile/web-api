// <copyright file="RfqUploadsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Api.Procurement;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class RfqUploadsTests
{
    [Theory]
    [InlineData(null, true, true)]
    [InlineData(null, false, false)]
    [InlineData("1", false, true)]
    [InlineData("TRUE", false, true)]
    [InlineData(" on ", false, true)]
    [InlineData("yes", false, true)]
    [InlineData("0", true, false)]
    [InlineData("false", true, false)]
    [InlineData("", true, false)]
    public void Flag_ReadsTheCommonTruthyTexts(string? text, bool fallback, bool expected) =>
        Assert.Equal(expected, RfqUploads.Flag(text, fallback));

    [Fact]
    public async Task ReadAsync_ReturnsNothingWithoutAFile() =>
        Assert.Null(await RfqUploads.ReadAsync(null, CancellationToken.None));

    [Fact]
    public async Task ReadAsync_ReadsTheNameTheTypeAndTheBytes()
    {
        var content = new MemoryStream(Encoding.UTF8.GetBytes("hello"));
        var file = new FormFile(content, 0, content.Length, "file", "greeting.txt") { Headers = new HeaderDictionary(), ContentType = "text/plain" };

        var result = await RfqUploads.ReadAsync(file, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(("greeting.txt", "text/plain"), (result.FileName, result.ContentType));
        Assert.Equal("hello", Encoding.UTF8.GetString(result.Content.Span));
    }

    [Fact]
    public void ToJson_KeepsTextFieldsAsStringsAndParsesTheLinesField()
    {
        var form = new FormCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["action"] = "submit",
            ["lines"] = /*lang=json,strict*/ """[{"rfq_line_id":"x","unit_price":5}]""",
        });

        var json = RfqUploads.ToJson(form);

        Assert.Equal("submit", json.GetProperty("action").GetString());
        Assert.Equal(1, json.GetProperty("lines").GetArrayLength());
        Assert.Equal(5, json.GetProperty("lines")[0].GetProperty("unit_price").GetInt32());
    }

    [Fact]
    public void ToJson_KeepsALinesFieldThatIsNotJsonAsAString()
    {
        var form = new FormCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { ["lines"] = "not json" });

        var json = RfqUploads.ToJson(form);

        Assert.Equal("not json", json.GetProperty("lines").GetString());
    }

    [Fact]
    public void ToJson_RejectsAMissingForm() =>
        Assert.Throws<ArgumentNullException>(() => RfqUploads.ToJson(null!));
}

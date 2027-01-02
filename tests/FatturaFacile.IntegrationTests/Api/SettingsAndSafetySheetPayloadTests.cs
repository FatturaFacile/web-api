// <copyright file="SettingsAndSafetySheetPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.DocumentTrust;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class SettingsAndSafetySheetPayloadTests
{
    [Fact]
    public async Task Preservation_TellsAbsentNullAndSentApart()
    {
        var absent = await Preservation("{}");
        var empty = await Preservation(/*lang=json,strict*/ """{ "retention_years": null, "timestamp": null }""");
        var named = await Preservation(/*lang=json,strict*/ """{ "retention_years": { "invoice": 10, "ddt": "5", "other": true }, "timestamp": { "tsa_url": "https://tsa.test" } }""");
        var listed = await Preservation(/*lang=json,strict*/ """{ "retention_years": [ 1, "x" ], "timestamp": [] }""");

        Assert.False(absent.RetentionYears.HasValue);
        Assert.False(absent.Timestamp.HasValue);
        Assert.True(empty.RetentionYears.HasValue);
        Assert.Null(empty.RetentionYears.Value);
        Assert.Null(empty.Timestamp.Value);
        Assert.Equal((10, 5, null), (named.RetentionYears.Value!["invoice"], named.RetentionYears.Value["ddt"], named.RetentionYears.Value["other"]));
        Assert.Equal("https://tsa.test", named.Timestamp.Value!.TsaUrl.Value);
        Assert.Equal((1, null), (listed.RetentionYears.Value!["0"], listed.RetentionYears.Value["1"]));
        Assert.False(listed.Timestamp.Value!.TsaUrl.HasValue);
    }

    [Theory]
    [InlineData("""["a",2]""", "a,2")]
    [InlineData("""{ "a": 1 }""", null)]
    [InlineData("explosive", null)]
    public void SafetySheetForm_ReadsAJsonListOfHazardClasses(string sent, string? expected)
    {
        var json = SafetySheetPayload.ToJson(Form(("hazard_classes", sent)));

        var classes = json.GetProperty("hazard_classes");
        Assert.Equal(expected, classes.ValueKind == JsonValueKind.Array ? string.Join(',', classes.EnumerateArray().Select(c => c.GetString())) : null);
    }

    [Fact]
    public void SafetySheetForm_GathersTheIndexedHazardClasses()
    {
        var json = SafetySheetPayload.ToJson(Form(("hazard_classes[0]", "a"), ("hazard_classes[]", string.Empty), ("title", "t")));

        Assert.Equal("a", Assert.Single(json.GetProperty("hazard_classes").EnumerateArray()).GetString());
        Assert.Equal("t", json.GetProperty("title").GetString());
    }

    [Fact]
    public async Task SafetySheetFile_IsReadOnlyWhenSent()
    {
        var file = new FormFile(new MemoryStream(new byte[3]), 0, 3, "file", "a.pdf") { Headers = new HeaderDictionary(), ContentType = "application/pdf" };

        var read = await SafetySheetPayload.ReadFileAsync(file, CancellationToken.None);

        Assert.NotNull(read);
        Assert.Null(await SafetySheetPayload.ReadFileAsync(file: null, CancellationToken.None));
    }

    private static Task<SavePreservationSettingsCommand> Preservation(string body) =>
        DocumentTrustSettingsPayload.PreservationAsync(Json(body), new AcceptAllValidator<SavePreservationSettingsCommand>(), CancellationToken.None);

    private static FormCollection Form(params (string Key, string Value)[] fields) =>
        new(fields.ToDictionary(f => f.Key, f => new StringValues(f.Value), StringComparer.Ordinal));
}

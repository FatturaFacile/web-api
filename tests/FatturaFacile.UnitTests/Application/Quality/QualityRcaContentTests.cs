// <copyright file="QualityRcaContentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Quality.Analyses;
using FatturaFacile.Application.Quality.Nonconformities;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Quality;

/// <summary>The content of the root cause analyses.</summary>
public sealed class QualityRcaContentTests
{
    [Theory]
    [InlineData("five_whys", null, "content.whys")]
    [InlineData("five_whys", /*lang=json,strict*/ """{"whys":[]}""", "content.whys")]
    [InlineData("five_whys", /*lang=json,strict*/ """{"whys":"x"}""", "content.whys")]
    [InlineData("five_whys", /*lang=json,strict*/ """{"whys":[1]}""", "content.whys.0")]
    [InlineData("five_whys", /*lang=json,strict*/ """{"whys":[{"question":2,"answer":"a"}]}""", "content.whys.0.question")]
    [InlineData("five_whys", /*lang=json,strict*/ """{"whys":[{"answer":" "}]}""", "content.whys.0.answer")]
    [InlineData("ishikawa", /*lang=json,strict*/ """{"categories":{}}""", "content.categories")]
    [InlineData("ishikawa", /*lang=json,strict*/ """{"categories":{"money":[]}}""", "content.categories")]
    [InlineData("ishikawa", /*lang=json,strict*/ """{"categories":{"man":[{"sub_causes":[""]}]}}""", "content.categories.man.0.text")]
    [InlineData("eight_d", "{}", "content")]
    [InlineData("eight_d", /*lang=json,strict*/ """{"d1":{"members":[{}]}}""", "content.d1.members.0.name")]
    [InlineData("eight_d", /*lang=json,strict*/ """{"d3":{"actions":[{"description":"a","verified":"y"}]}}""", "content.d3.actions.0.verified")]
    [InlineData("eight_d", /*lang=json,strict*/ """{"d4":{"analysis_ids":["x"]}}""", "content.d4.analysis_ids")]
    [InlineData("eight_d", /*lang=json,strict*/ """{"d7":{"measures":[{"type":"x","description":"d"}]}}""", "content.d7.measures.0.type")]
    public void Check_RejectsAWrongDocument(string method, string? json, string field)
    {
        var failures = new List<ValidationFailure>();

        RcaContentValidation.Check(failures, method, Parse(json));

        Assert.Contains(failures, f => string.Equals(f.PropertyName, field, StringComparison.Ordinal));
    }

    [Fact]
    public void Check_IgnoresAnUnknownMethod()
    {
        var failures = new List<ValidationFailure>();

        RcaContentValidation.Check(failures, "other", content: null);

        Assert.Empty(failures);
    }

    [Fact]
    public void Normalise_KeepsOnlyTheDocumentedKeys()
    {
        var whys = RcaContent.Normalise("five_whys", Parse(/*lang=json,strict*/ """{"whys":[{"answer":"a","extra":1}],"other":true}"""));
        var fish = RcaContent.Normalise("ishikawa", Parse(/*lang=json,strict*/ """{"categories":{"man":[{"text":"t","sub_causes":["s"]}]}}"""));
        var report = RcaContent.Normalise("eight_d", Parse(/*lang=json,strict*/ """{"d1":{"leader":"L","x":1},"d2":{"who":"w","x":1},"d4":{"analysis_ids":[]},"d8":{"closed":true}}"""));

        Assert.Equal(/*lang=json,strict*/ """{"whys":[{"question":null,"answer":"a"}]}""", whys);
        Assert.Contains("\"measurement\":[]", fish, StringComparison.Ordinal);
        Assert.DoesNotContain("\"x\"", report, StringComparison.Ordinal);
        Assert.Contains("\"closed\":true", report, StringComparison.Ordinal);
        Assert.Equal("{}", RcaContent.Normalise("other", content: null));
    }

    [Fact]
    public void ReportLines_ListTheSectionsWithText()
    {
        var lines = RcaReportLines.Of(/*lang=json,strict*/ """{"categories":{"man":[{"text":"t","sub_causes":["s"]}],"method":[]},"d8":{"closed":true}}""").ToList();

        Assert.Equal(["  man: t; s"], lines);
    }

    private static JsonElement? Parse(string? json) => json is null ? null : JsonSerializer.Deserialize<JsonElement>(json);
}

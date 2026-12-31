// <copyright file="DashboardFiltersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.BusinessIntelligence;

namespace FatturaFacile.UnitTests.BusinessIntelligence;

/// <summary>The shape of the filters of a dashboard.</summary>
public sealed class DashboardFiltersTests
{
    /// <summary>Absent and empty filters store nothing.</summary>
    /// <param name="json">The filters.</param>
    [Theory]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData(/*lang=json,strict*/ "{\"filters\":[],\"period\":{}}")]
    public void Normalize_StoresNothingForEmptyFilters(string json)
    {
        var element = Parse(json);

        Assert.Empty(DashboardFilters.Errors(element));
        Assert.Null(DashboardFilters.Normalize(element));
        Assert.Null(DashboardFilters.Normalize(filters: null));
    }

    /// <summary>Only the declared properties are stored.</summary>
    [Fact]
    public void Normalize_KeepsTheDeclaredProperties()
    {
        var element = Parse(/*lang=json,strict*/ "{\"period\":{\"preset\":\"last_month\",\"sql\":1},\"filters\":[{\"field\":\"customer\",\"operator\":\"eq\",\"value\":\"Acme\",\"extra\":2}],\"other\":true}");

        Assert.Empty(DashboardFilters.Errors(element));
        Assert.Equal(
            /*lang=json,strict*/ "{\"period\":{\"preset\":\"last_month\"},\"filters\":[{\"field\":\"customer\",\"operator\":\"eq\",\"value\":\"Acme\"}]}",
            DashboardFilters.Normalize(element));
    }

    /// <summary>Each wrong part is reported on its own field.</summary>
    /// <param name="json">The filters.</param>
    /// <param name="field">The field of the error.</param>
    [Theory]
    [InlineData("5", "filters")]
    [InlineData(/*lang=json,strict*/ "{\"period\":5}", "filters.period")]
    [InlineData(/*lang=json,strict*/ "{\"period\":{\"preset\":\"ever\"}}", "filters.period.preset")]
    [InlineData(/*lang=json,strict*/ "{\"period\":{\"from\":\"2026-01-01\"}}", "filters.period.to")]
    [InlineData(/*lang=json,strict*/ "{\"period\":{\"to\":\"2026-01-01\"}}", "filters.period.from")]
    [InlineData(/*lang=json,strict*/ "{\"period\":{\"from\":\"01.01.2026\",\"to\":\"2026-01-31\"}}", "filters.period.from")]
    [InlineData(/*lang=json,strict*/ "{\"period\":{\"from\":\"2026-02-01\",\"to\":\"2026-01-01\"}}", "filters.period.to")]
    [InlineData(/*lang=json,strict*/ "{\"filters\":5}", "filters.filters")]
    [InlineData(/*lang=json,strict*/ "{\"filters\":[5]}", "filters.filters.0")]
    [InlineData(/*lang=json,strict*/ "{\"filters\":[{\"operator\":\"eq\"}]}", "filters.filters.0.field")]
    [InlineData(/*lang=json,strict*/ "{\"filters\":[{\"field\":\"a\",\"operator\":\"\"}]}", "filters.filters.0.operator")]
    public void Errors_NameTheField(string json, string field) =>
        Assert.Contains(DashboardFilters.Errors(Parse(json)), e => string.Equals(e.Field, field, StringComparison.Ordinal));

    /// <summary>A very large document is refused.</summary>
    [Fact]
    public void Errors_LimitTheSize()
    {
        var value = new string('a', DashboardFilters.MaxLength);
        var element = Parse("{\"filters\":[{\"field\":\"a\",\"operator\":\"eq\",\"value\":\"" + value + "\"}]}");

        Assert.Single(DashboardFilters.Errors(element));
    }

    private static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}

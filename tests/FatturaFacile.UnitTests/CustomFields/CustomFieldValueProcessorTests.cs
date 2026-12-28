// <copyright file="CustomFieldValueProcessorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.CustomFields;
using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.UnitTests.CustomFields;

/// <summary>Validation, merging, casting and formulas of record values.</summary>
public sealed class CustomFieldValueProcessorTests
{
    private static readonly Dictionary<string, object?> Standard = new(StringComparer.Ordinal) { ["sale_price"] = 10L, ["type"] = "customer" };
    private static readonly Dictionary<string, object?> None = [with(StringComparer.Ordinal)];

    /// <summary>Every operator of a rule.</summary>
    /// <param name="condition">The condition.</param>
    /// <param name="expected">Whether it holds.</param>
    [Theory]
    [InlineData(/*lang=json,strict*/ """{"field":"sale_price","value":"10"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"sale_price","operator":"neq","value":10}""", false)]
    [InlineData(/*lang=json,strict*/ """{"field":"sale_price","operator":"gt","value":9}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"sale_price","operator":"gte","value":10}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"sale_price","operator":"lt","value":10}""", false)]
    [InlineData(/*lang=json,strict*/ """{"field":"sale_price","operator":"lte","value":10}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"type","operator":"gt","value":1}""", false)]
    [InlineData(/*lang=json,strict*/ """{"field":"type","operator":"in","value":["customer"]}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"type","operator":"not_in","value":["customer"]}""", false)]
    [InlineData(/*lang=json,strict*/ """{"field":"type","operator":"in","value":"customer"}""", false)]
    [InlineData(/*lang=json,strict*/ """{"field":"missing","operator":"empty"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"type","operator":"not_empty"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"type","operator":"contains","value":"TOM"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"custom.tags","operator":"contains","value":"b"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"custom.flag","value":"yes"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"type","operator":"nope"}""", false)]
    public void Conditions_Operators(string condition, bool expected)
    {
        var context = CustomFieldValueProcessor.Context(Standard, new Dictionary<string, object?>(StringComparer.Ordinal) { ["tags"] = new List<object?> { "a", "b" }, ["flag"] = true });

        var passes = ConditionEvaluator.Passes(Json($$"""{"conditions":[{{condition}}]}"""), context);

        Assert.Equal(expected, passes);
    }

    /// <summary>Groups combine, a missing rule passes and too deep a nesting fails.</summary>
    [Fact]
    public void Conditions_Groups()
    {
        const string no = /*lang=json,strict*/ """{"field":"type","value":"x"}""";
        const string yes = /*lang=json,strict*/ """{"field":"type","value":"customer"}""";
        var deep = yes;
        for (var level = 0; level < 9; level++)
        {
            deep = $$"""{"conditions":[{{deep}}]}""";
        }

        Assert.True(ConditionEvaluator.Passes(rule: null, Standard));
        Assert.True(ConditionEvaluator.Passes(Json("{}"), Standard));
        Assert.True(ConditionEvaluator.Passes(Json($$"""{"combinator":"or","conditions":[{{no}},{{yes}}]}"""), Standard));
        Assert.False(ConditionEvaluator.Passes(Json($$"""{"conditions":[{{yes}},{{no}}]}"""), Standard));
        Assert.False(ConditionEvaluator.Passes(Json(deep), Standard));
    }

    /// <summary>Each type refuses wrong values.</summary>
    /// <param name="type">The field type.</param>
    /// <param name="config">The settings.</param>
    /// <param name="value">The value sent.</param>
    /// <param name="code">The expected error, or null.</param>
    [Theory]
    [InlineData("text", "{}", "\"ok\"", null)]
    [InlineData("text", "{}", "5", "string")]
    [InlineData("text", /*lang=json,strict*/ """{"max_length":2}""", "\"abc\"", "max")]
    [InlineData("text", /*lang=json,strict*/ """{"min_length":2}""", "\"a\"", "min")]
    [InlineData("text", /*lang=json,strict*/ """{"pattern":"^[0-9]+$"}""", "\"a\"", "pattern_mismatch")]
    [InlineData("number", "{}", "\"x\"", "numeric")]
    [InlineData("number", "{}", "1.5", "integer")]
    [InlineData("number", /*lang=json,strict*/ """{"precision":1}""", "1.25", "numeric")]
    [InlineData("number", /*lang=json,strict*/ """{"min":2}""", "1", "min")]
    [InlineData("number", /*lang=json,strict*/ """{"max":2}""", "3", "max")]
    [InlineData("date", "{}", "\"2026-02-30\"", "regex")]
    [InlineData("date", "{}", "\"2026-02-28\"", null)]
    [InlineData("date", /*lang=json,strict*/ """{"include_time":true}""", "\"2026-02-28T10:00:00\"", null)]
    [InlineData("boolean", "{}", "\"maybe\"", "boolean")]
    [InlineData("boolean", "{}", "\"1\"", null)]
    [InlineData("select", /*lang=json,strict*/ """{"options":[{"value":"a"}]}""", "\"b\"", "in")]
    [InlineData("select", /*lang=json,strict*/ """{"options":[{"value":"a"}]}""", "1", "string")]
    [InlineData("multiselect", /*lang=json,strict*/ """{"options":[{"value":"a"}]}""", "\"a\"", "array")]
    [InlineData("multiselect", /*lang=json,strict*/ """{"options":[{"value":"a"}]}""", """["a","z"]""", "in")]
    [InlineData("entity_reference", /*lang=json,strict*/ """{"target_entity":"customer"}""", "\"nobody\"", "invalid_reference")]
    [InlineData("entity_reference", /*lang=json,strict*/ """{"target_entity":"customer"}""", "4", "string")]
    public void Check_Types(string type, string config, string value, string? code)
    {
        CustomFieldDefinition[] definitions = [Field("f", type, config)];

        var errors = CustomFieldValueProcessor.Check(definitions, Standard, None, Values("f", value), (_, _) => false);

        Assert.Equal(code, errors.SingleOrDefault()?.Code);
    }

    /// <summary>Unknown keys are refused unless already stored; required follows visibility and rules.</summary>
    [Fact]
    public void Check_KeysAndRequired()
    {
        var required = Field("a", "text");
        required.IsRequired = true;
        var hidden = Field("b", "text");
        hidden.IsRequired = true;
        hidden.VisibilityRuleJson = /*lang=json,strict*/ """{"conditions":[{"field":"type","value":"supplier"}]}""";
        var conditional = Field("c", "text");
        conditional.RequiredRuleJson = /*lang=json,strict*/ """{"conditions":[{"field":"sale_price","operator":"gt","value":5}]}""";
        var stored = new Dictionary<string, object?>(StringComparer.Ordinal) { ["a"] = "kept", ["old"] = "archived" };

        var errors = CustomFieldValueProcessor.Check([required, hidden, conditional], Standard, stored, Values("old", "\"archived\""), (_, _) => true);
        var cleared = CustomFieldValueProcessor.Check([required], Standard, stored, Values("a", "\"\""), (_, _) => true);
        var unknown = CustomFieldValueProcessor.Check([required], Standard, stored, Values("ghost", "1"), (_, _) => true);

        Assert.Equal(["custom_fields.c"], errors.Select(e => e.Field));
        Assert.Equal("required", Assert.Single(cleared).Code);
        Assert.Equal("unknown_custom_field", Assert.Single(unknown).Code);
    }

    /// <summary>Values merge, are cast, and formulas are computed from them in any order.</summary>
    [Fact]
    public void Apply_MergesCastsAndComputes()
    {
        var total = Field("total", "formula", /*lang=json,strict*/ """{"expression":"twice + 1","precision":0}""");
        var twice = Field("twice", "formula", /*lang=json,strict*/ """{"expression":"qty * 2"}""");
        var broken = Field("broken", "formula", /*lang=json,strict*/ """{"expression":"1 +"}""");
        CustomFieldDefinition[] definitions =
        [
            total,
            twice,
            broken,
            Field("qty", "number"),
            Field("flag", "boolean"),
            Field("tags", "multiselect"),
            Field("name", "text"),
        ];
        var stored = new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = "old", ["keep"] = "x", ["broken"] = 1L };
        var submitted = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["qty"] = "3",
            ["flag"] = "0",
            ["tags"] = new List<object?> { "a", "a" },
            ["name"] = null,
            ["total"] = 999L,
        };

        var values = CustomFieldValueProcessor.Apply(definitions, Standard, stored, submitted);

        Assert.Equal(3L, values["qty"]);
        Assert.False(Assert.IsType<bool>(values["flag"]));
        Assert.Single((IReadOnlyList<object?>)values["tags"]!);
        Assert.False(values.ContainsKey("name"));
        Assert.False(values.ContainsKey("broken"));
        Assert.Equal("x", values["keep"]);
        Assert.Equal(6L, values["twice"]);
        Assert.Equal(7L, values["total"]);
    }

    /// <summary>The list parameters accept every written form and report unknown operators.</summary>
    [Fact]
    public void ListQuery_Parses()
    {
        var query = CustomFieldListQuery.Parse(
        [
            Pair("cf_filter[a]", "x:y"),
            Pair("cf_filter[b]", "gte:10"),
            Pair("cf_filter[c][in]", "1,2"),
            Pair("cf_filter[d]", "empty:"),
            Pair("cf_sort", "-b"),
            Pair("page", "1"),
        ]);
        var bad = CustomFieldListQuery.Parse([Pair("cf_filter[a][drop]", "1"), Pair("cf_filter", "x")]);

        Assert.Equal(
            [("a", "eq", "x:y"), ("b", "gte", "10"), ("c", "in", "1,2"), ("d", "empty", string.Empty)],
            query.Conditions.Select(c => (c.Key, c.Operator, c.Value)));
        Assert.Equal("-b", query.Sort);
        Assert.False(query.HasUnknownOperator);
        Assert.True(bad.HasUnknownOperator);
        Assert.True(bad.HasScalarFilter);
        Assert.True(bad.IsEmpty);
    }

    private static KeyValuePair<string, IReadOnlyList<string?>> Pair(string key, string value) => KeyValuePair.Create(key, (IReadOnlyList<string?>)[value]);

    private static JsonElement Json(string text)
    {
        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }

    private static Dictionary<string, object?> Values(string key, string json) =>
        new(StringComparer.Ordinal) { [key] = CustomFieldScalars.FromJson(Json(json)) };

    private static CustomFieldDefinition Field(string key, string type, string config = "{}") =>
        new() { EntityType = "product", Key = key, Label = key, Type = type, ConfigJson = config };
}

// <copyright file="CustomFieldDefinitionRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.CustomFields;
using FatturaFacile.Domain.CustomFields;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.CustomFields;

/// <summary>The configuration checks, the rule inspector and the map of a definition.</summary>
public sealed class CustomFieldDefinitionRulesTests
{
    /// <summary>Each type checks its settings.</summary>
    /// <param name="type">The type.</param>
    /// <param name="config">The settings.</param>
    /// <param name="code">The expected code, or empty.</param>
    [Theory]
    [InlineData("select", "{}", "options_required")]
    [InlineData("select", """{"options":[]}""", "options_required")]
    [InlineData("multiselect", """{"options":[{"value":"a"},{"value":"a"}]}""", "options_invalid")]
    [InlineData("select", """{"options":[{"value":" "}]}""", "options_invalid")]
    [InlineData("select", """{"options":["a"]}""", "options_invalid")]
    [InlineData("select", """{"options":[{"value":1},{"value":"b"}]}""", "")]
    [InlineData("number", "{}", "")]
    [InlineData("number", """{"precision":7}""", "precision_invalid")]
    [InlineData("number", """{"precision":"x"}""", "precision_invalid")]
    [InlineData("number", """{"min":5,"max":1}""", "range_invalid")]
    [InlineData("number", """{"min":1,"max":"5","precision":"2"}""", "")]
    [InlineData("text", """{"pattern":"["}""", "pattern_invalid")]
    [InlineData("text", """{"pattern":"^a+$"}""", "")]
    [InlineData("entity_reference", """{"target_entity":"order"}""", "invalid_reference_target")]
    [InlineData("entity_reference", """{"target_entity":"user"}""", "")]
    [InlineData("formula", "{}", "formula_empty")]
    [InlineData("formula", """{"expression":"new_field + 1"}""", "formula_self_reference")]
    [InlineData("formula", """{"expression":"ghost + 1"}""", "formula_unknown_variable")]
    [InlineData("formula", """{"expression":"sale_price * custom.base"}""", "")]
    [InlineData("formula", """{"expression":"loop + 1"}""", "formula_cycle")]
    [InlineData("date", "{}", "")]
    public void Settings(string type, string config, string code)
    {
        List<CustomFieldDefinition> existing =
        [
            Field("base", "number", "{}"),
            Field("loop", "formula", """{"expression":"custom.new_field"}"""),
            Field("broken", "formula", """{"expression":"("}"""),
        ];

        var problems = DefinitionConfigValidator.Validate(Field("new_field", type, config), visibilityRule: null, requiredRule: null, existing);

        Assert.Equal(code, string.Join(',', problems.Select(p => p.Code)));
    }

    /// <summary>Rules are checked for structure and for the fields they read.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("{}", true)]
    [InlineData("""{"combinator":"or","conditions":[{"field":"sku","operator":"eq","value":1},{"conditions":[{"field":"custom.base","operator":"empty"}]}]}""", true)]
    [InlineData("""{"combinator":"xor"}""", false)]
    [InlineData("""{"conditions":{}}""", false)]
    [InlineData("""{"conditions":[1]}""", false)]
    [InlineData("""{"conditions":[{"field":"A b","operator":"eq"}]}""", false)]
    [InlineData("""{"conditions":[{"field":"sku","operator":"like"}]}""", false)]
    [InlineData("""{"conditions":[{"field":"custom.ghost","operator":"eq"}]}""", false)]
    [InlineData("""{"conditions":[{"field":"email","operator":"eq"}]}""", false)]
    public void Rules(string rule, bool valid)
    {
        using var document = JsonDocument.Parse(rule);
        List<CustomFieldDefinition> existing = [Field("base", "number", "{}")];

        var problems = DefinitionConfigValidator.Validate(Field("new_field", "text", "{}"), document.RootElement, document.RootElement, existing);

        Assert.Equal(valid ? 0 : 2, problems.Count);
    }

    /// <summary>A rule cannot nest without bound.</summary>
    [Fact]
    public void Rules_Depth()
    {
        var rule = """{"field":"sku","operator":"eq"}""";
        for (var level = 0; level < 9; level++)
        {
            rule = $$"""{"conditions":[{{rule}}]}""";
        }

        using var document = JsonDocument.Parse(rule);

        List<string> fields = [];

        Assert.False(ConditionRuleInspector.Inspect(document.RootElement, fields));
    }

    /// <summary>The map parses the stored JSON.</summary>
    [Fact]
    public void Mapping()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<CustomFieldsMappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();
        var field = Field("base", "number", "[]");
        field.DefaultValueJson = "5";

        var dto = configuration.CreateMapper().Map<CustomFieldDefinitionDto>(field);

        Assert.Equal(JsonValueKind.Object, dto.Config.ValueKind);
        Assert.Equal(5, dto.DefaultValue!.Value.GetInt32());
        Assert.Null(dto.RequiredRule);
        Assert.Null(dto.ArchivedAt);
    }

    private static CustomFieldDefinition Field(string key, string type, string config) =>
        new() { EntityType = CustomFieldEntities.Product, Key = key, Label = key, Type = type, ConfigJson = config };
}

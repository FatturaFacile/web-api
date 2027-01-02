// <copyright file="FieldMaskingAndInventoryQueryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Application.Iam.Roles;
using FatturaFacile.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class FieldMaskingAndInventoryQueryTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("IT12")]
    [InlineData("1234567890")]
    [InlineData("I234567890")]
    public void MaskIban_HidesWhatIsNotAnIban(string? value) =>
        Assert.Equal(FieldMasker.Mask, FieldMasker.MaskIban(value));

    [Fact]
    public void MaskIban_KeepsTheCountryAndTheLastCharacters()
    {
        var masked = FieldMasker.MaskIban("it60 x054 2811 1010 0000 0123 456");

        Assert.StartsWith("IT**", masked, StringComparison.Ordinal);
        Assert.EndsWith("456", masked, StringComparison.Ordinal);
    }

    [Fact]
    public void Apply_RemovesHiddenFieldsAndMasksTheOthers()
    {
        var rows = JsonNode.Parse(/*lang=json,strict*/ """[ { "salary": 10, "iban": "IT60X0542811101000000123456", "note": "n" }, { "iban": null }, 5 ]""")!;
        RoleFieldPolicyDto[] policies =
        [
            new("staff", "salary", "hidden", "amount"),
            new("staff", "iban", "masked", "iban"),
            new("staff", "note", "masked", "amount"),
            new("staff", "missing", "masked", "amount"),
        ];

        var applied = FieldMasker.Apply(rows, policies);

        Assert.Equal(["iban", "note", "salary"], applied);
        Assert.False(rows[0]!.AsObject().ContainsKey("salary"));
        Assert.Equal(FieldMasker.Mask, rows[0]!["note"]!.GetValue<string>());
        Assert.Equal(FieldMasker.Mask, rows[1]!["iban"]!.GetValue<string>());
        Assert.Empty(FieldMasker.Apply(data: null, policies));
    }

    [Fact]
    public void InventoryQuery_ReadsTheTypedValues()
    {
        var id = Guid.NewGuid();
        var query = Query(("id", id.ToString("D")), ("page", "2"), ("a", "YES"), ("b", "on"), ("c", "True"), ("d", "1"), ("e", "no"), ("blank", " "));

        Assert.Equal((id, true), InventoryQuery.Uuid(query, "id"));
        Assert.Equal((null, false), InventoryQuery.Uuid(query, "blank"));
        Assert.Equal(2, InventoryQuery.WholeNumber(query, "page"));
        Assert.Null(InventoryQuery.WholeNumber(query, "missing"));
        Assert.Equal([true, true, true, true, false], new[] { "a", "b", "c", "d", "e" }.Select(n => InventoryQuery.Boolean(query, n)!.Value));
        Assert.Null(InventoryQuery.Boolean(query, "missing"));
        Assert.Equal("2", InventoryQuery.AsObject(query).GetProperty("page").GetString());
    }

    [Fact]
    public void InventoryQuery_RefusesValuesOfTheWrongType()
    {
        var query = Query(("stock_id", "x"), ("page", "1.5"));

        _ = Assert.Throws<FieldRuleViolationException>(() => InventoryQuery.Uuid(query, "stock_id"));
        _ = Assert.Throws<FieldRuleViolationException>(() => InventoryQuery.WholeNumber(query, "page"));
    }

    private static QueryCollection Query(params (string Key, string Value)[] pairs) =>
        new(pairs.ToDictionary(p => p.Key, p => new StringValues(p.Value), StringComparer.Ordinal));
}

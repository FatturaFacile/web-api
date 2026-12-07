// <copyright file="AddIntercompanyMappingCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AddIntercompanyMappingCommandValidatorTests
{
    [Theory]
    [InlineData("receivable_payable")]
    [InlineData("revenue_cost")]
    [InlineData("investment_equity")]
    public async Task Validate_AcceptsEveryMappingType(string type) =>
        Assert.Empty(Properties(await new AddIntercompanyMappingCommandValidator().ValidateAsync(Valid() with { MappingType = type })));

    [Fact]
    public async Task Validate_RequiresTheTypeAndTheFirstAccount()
    {
        var result = await new AddIntercompanyMappingCommandValidator().ValidateAsync(new AddIntercompanyMappingCommand(Guid.NewGuid()));

        Assert.Equal(["account_a_id", "mapping_type"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The mapping type field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The account a id field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownType()
    {
        var result = await new AddIntercompanyMappingCommandValidator().ValidateAsync(Valid() with { MappingType = "nope" });

        Assert.Equal(["mapping_type"], Properties(result));
        Assert.Equal("The selected mapping type is invalid.", result.Errors[0].ErrorMessage);
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static AddIntercompanyMappingCommand Valid() =>
        new(Guid.NewGuid()) { MappingType = "revenue_cost", AccountAId = Guid.NewGuid() };
}

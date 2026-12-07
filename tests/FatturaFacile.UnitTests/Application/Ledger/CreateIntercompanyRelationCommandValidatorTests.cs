// <copyright file="CreateIntercompanyRelationCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateIntercompanyRelationCommandValidatorTests
{
    private readonly ConsolidationHarness _harness = new();
    private readonly Guid _groupId;

    public CreateIntercompanyRelationCommandValidatorTests()
    {
        var group = _harness.AddGroup();
        _groupId = group.Id;
        _ = _harness.AddMember(group, _harness.Parent);
        _ = _harness.AddMember(group, _harness.Subsidiary);
    }

    [Fact]
    public async Task Validate_AcceptsACompleteCommand()
    {
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid())));
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { ToleranceAmount = 0m, Currency = "EUR", Description = "d" })));
    }

    [Fact]
    public async Task Validate_RequiresBothCompanies()
    {
        var result = await Validator().ValidateAsync(new CreateIntercompanyRelationCommand(_groupId));

        Assert.Equal(["entity_a_tenant_id", "entity_b_tenant_id"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The entity a tenant id field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The entity b tenant id field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_LeavesAnUnknownGroupToTheHandler() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { EntityATenantId = _harness.Outsider.Id, GroupId = Guid.NewGuid() })));

    [Fact]
    public async Task Validate_RequiresTheCompaniesToDifferAndToBeMembers()
    {
        var same = await Validator().ValidateAsync(Valid() with { EntityBTenantId = _harness.Parent.Id });
        var outsiderA = await Validator().ValidateAsync(Valid() with { EntityATenantId = _harness.Outsider.Id });
        var outsiderB = await Validator().ValidateAsync(Valid() with { EntityBTenantId = _harness.Outsider.Id });

        Assert.Equal(["entity_b_tenant_id"], Properties(same));
        Assert.Equal(["entity_a_tenant_id"], Properties(outsiderA));
        Assert.Equal(ConsolidationErrors.NotAMemberMessage, outsiderA.Errors[0].ErrorMessage);
        Assert.Equal(["entity_b_tenant_id"], Properties(outsiderB));
    }

    [Fact]
    public async Task Validate_KeepsTheToleranceNonNegativeWithFourDecimals()
    {
        var negative = await Validator().ValidateAsync(Valid() with { ToleranceAmount = -1m });
        var decimals = await Validator().ValidateAsync(Valid() with { ToleranceAmount = 0.12345m });

        Assert.Equal(["tolerance_amount"], Properties(negative));
        Assert.Equal("The tolerance amount field must have 0-4 decimal places.", decimals.Errors[0].ErrorMessage);
    }

    [Theory]
    [InlineData("eur")]
    [InlineData("EU")]
    [InlineData("EURO")]
    [InlineData("E1R")]
    public async Task Validate_RequiresThreeCapitalLettersForTheCurrency(string currency)
    {
        var result = await Validator().ValidateAsync(Valid() with { Currency = currency });

        Assert.Equal(["currency"], Properties(result));
    }

    [Fact]
    public async Task Validate_KeepsTheDescriptionWithinItsLimit()
    {
        var result = await Validator().ValidateAsync(Valid() with { Description = new string('d', IntercompanyRelation.DescriptionMaxLength + 1) });

        Assert.Equal(["description"], Properties(result));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private CreateIntercompanyRelationCommandValidator Validator() => new(_harness.MemberCheck);

    private CreateIntercompanyRelationCommand Valid() =>
        new(_groupId) { EntityATenantId = _harness.Parent.Id, EntityBTenantId = _harness.Subsidiary.Id };
}

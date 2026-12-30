// <copyright file="SaveConsolidationMemberCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveConsolidationMemberCommandValidatorTests
{
    private readonly ConsolidationHarness _harness = new();
    private readonly Guid _groupId = Guid.NewGuid();

    [Fact]
    public async Task Validate_AcceptsAnAdditionAndAChange()
    {
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid())));
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { MemberId = Guid.NewGuid(), MemberTenantId = null })));
    }

    [Fact]
    public async Task Validate_RequiresTheTenantTheOwnershipAndTheMethod()
    {
        var result = await Validator().ValidateAsync(new SaveConsolidationMemberCommand(_groupId));

        Assert.Equal(["consolidation_method", "member_tenant_id", "ownership_percentage"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The member tenant id field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsATenantTheUserCannotAccessOrThatDoesNotExist()
    {
        var outsider = await Validator().ValidateAsync(Valid() with { MemberTenantId = _harness.Outsider.Id });
        var unknown = await Validator().ValidateAsync(Valid() with { MemberTenantId = Guid.NewGuid() });

        Assert.Equal(["member_tenant_id"], Properties(outsider));
        Assert.Equal(ConsolidationErrors.TenantInvalidMessage, outsider.Errors[0].ErrorMessage);
        Assert.Equal(["member_tenant_id"], Properties(unknown));
    }

    [Fact]
    public async Task Validate_AcceptsATenantTheUserBelongsToAndRejectsAnExistingMember()
    {
        var group = _harness.AddGroup();
        var accepted = await Validator().ValidateAsync(Valid() with { GroupId = group.Id, MemberTenantId = _harness.Subsidiary.Id });
        _ = _harness.AddMember(group, _harness.Subsidiary);

        var duplicate = await Validator().ValidateAsync(Valid() with { GroupId = group.Id, MemberTenantId = _harness.Subsidiary.Id });

        Assert.Empty(Properties(accepted));
        Assert.Equal(["member_tenant_id"], Properties(duplicate));
        Assert.Equal(ConsolidationErrors.MemberTakenMessage, duplicate.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_ProhibitsTheTenantOnAChange()
    {
        var result = await Validator().ValidateAsync(Valid() with { MemberId = Guid.NewGuid() });

        Assert.Equal(["member_tenant_id"], Properties(result));
        Assert.Equal("The member tenant id field is prohibited.", result.Errors[0].ErrorMessage);
    }

    [Theory]
    [InlineData(0, "The ownership percentage field must be greater than 0.")]
    [InlineData(-5, "The ownership percentage field must be greater than 0.")]
    [InlineData(100.01, "The ownership percentage field must be less than or equal to 100.")]
    [InlineData(50.12345, "The ownership percentage field must have 0-4 decimal places.")]
    public async Task Validate_KeepsTheOwnershipInRange(double value, string message)
    {
        var result = await Validator().ValidateAsync(Valid() with { OwnershipPercentage = Math.Round((decimal)value, 8, MidpointRounding.ToEven) });

        Assert.Equal(["ownership_percentage"], Properties(result));
        Assert.Equal(message, result.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_ChecksTheMethodAndTheBasisAgainstTheirVocabularies()
    {
        var result = await Validator().ValidateAsync(Valid() with { ConsolidationMethod = "nope", ConsolidationBasis = "nope" });

        Assert.Equal(["consolidation_basis", "consolidation_method"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected consolidation method is invalid.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_KeepsTheOffsetBetweenMinusElevenAndEleven()
    {
        var low = await Validator().ValidateAsync(Valid() with { FiscalYearOffsetMonths = -12 });
        var high = await Validator().ValidateAsync(Valid() with { FiscalYearOffsetMonths = 12 });
        var edge = await Validator().ValidateAsync(Valid() with { FiscalYearOffsetMonths = 11 });

        Assert.Equal(["fiscal_year_offset_months"], Properties(low));
        Assert.Equal(["fiscal_year_offset_months"], Properties(high));
        Assert.Empty(Properties(edge));
    }

    [Fact]
    public async Task Validate_KeepsTheTaxRateBetweenZeroAndOneHundredWithFourDecimals()
    {
        var high = await Validator().ValidateAsync(Valid() with { TaxRate = 101m });
        var decimals = await Validator().ValidateAsync(Valid() with { TaxRate = 1.12345m });
        var fine = await Validator().ValidateAsync(Valid() with { TaxRate = 0m });

        Assert.Equal(["tax_rate"], Properties(high));
        Assert.Equal("The tax rate field must have 0-4 decimal places.", decimals.Errors[0].ErrorMessage);
        Assert.Empty(Properties(fine));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private SaveConsolidationMemberCommandValidator Validator() => new(_harness.Members, _harness.Directory);

    private SaveConsolidationMemberCommand Valid() =>
        new(_groupId) { MemberTenantId = _harness.Subsidiary.Id, OwnershipPercentage = 60m, ConsolidationMethod = "full" };
}

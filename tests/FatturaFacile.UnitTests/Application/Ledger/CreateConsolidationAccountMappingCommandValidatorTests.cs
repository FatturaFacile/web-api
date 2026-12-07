// <copyright file="CreateConsolidationAccountMappingCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateConsolidationAccountMappingCommandValidatorTests
{
    private readonly ConsolidationHarness _harness = new();
    private readonly ConsolidationGroup _group;

    public CreateConsolidationAccountMappingCommandValidatorTests()
    {
        _group = _harness.AddGroup();
        _ = _harness.AddMember(_group, _harness.Parent);
        _ = _harness.AddMember(_group, _harness.Subsidiary, 60m);
    }

    [Fact]
    public async Task Validate_AcceptsACompleteCommand() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid())));

    [Fact]
    public async Task Validate_LeavesAnUnknownGroupToTheHandler() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { MemberTenantId = _harness.Outsider.Id, GroupId = Guid.NewGuid() })));

    [Fact]
    public async Task Validate_RequiresTheMemberTheAccountAndTheCode()
    {
        var result = await Validator().ValidateAsync(new CreateConsolidationAccountMappingCommand(_group.Id));

        Assert.Equal(["account_id", "group_account_code", "member_tenant_id"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The member tenant id field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The account id field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The group account code field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_TheMemberMustBelongToTheGroup()
    {
        var result = await Validator().ValidateAsync(Valid() with { MemberTenantId = _harness.Outsider.Id });

        Assert.Equal(["member_tenant_id"], Properties(result));
        Assert.Equal(ConsolidationErrors.NotAMemberMessage, result.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_AnAccountIsMappedOncePerMember()
    {
        var account = Guid.NewGuid();
        _harness.AccountMappings.Items.Add(new ConsolidationAccountMapping(_group.Id, _harness.Parent.Id, account, "1000", null));

        var duplicate = await Validator().ValidateAsync(Valid() with { AccountId = account });
        var otherMember = await Validator().ValidateAsync(Valid() with { AccountId = account, MemberTenantId = _harness.Subsidiary.Id });

        Assert.Equal(["account_id"], Properties(duplicate));
        Assert.Equal(ConsolidationErrors.AccountMappedMessage, duplicate.Errors[0].ErrorMessage);
        Assert.Empty(Properties(otherMember));
    }

    [Fact]
    public async Task Validate_KeepsTheCodeAndTheNameWithinTheirLimits()
    {
        var result = await Validator().ValidateAsync(Valid() with
        {
            GroupAccountCode = new string('x', ConsolidationGroup.CodeMaxLength + 1),
            GroupAccountName = new string('x', ConsolidationAccountMapping.NameMaxLength + 1),
        });

        Assert.Equal(["group_account_code", "group_account_name"], Properties(result));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private CreateConsolidationAccountMappingCommandValidator Validator() => new(_harness.MemberCheck, _harness.AccountMappings);

    private CreateConsolidationAccountMappingCommand Valid() => new(_group.Id)
    {
        MemberTenantId = _harness.Parent.Id,
        AccountId = Guid.NewGuid(),
        GroupAccountCode = "1000",
        GroupAccountName = "Cash",
    };
}

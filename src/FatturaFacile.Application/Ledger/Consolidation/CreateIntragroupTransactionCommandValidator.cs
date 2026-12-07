// <copyright file="CreateIntragroupTransactionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Validates <see cref="CreateIntragroupTransactionCommand"/> (Laravel "StoreIntragroupTransactionRequest"): seller and buyer are two members
/// of the group, the relation (if any) belongs to the group, the asset type is known, the date and the two accounts are required, the amounts
/// have at most four decimals, the percentages are from 0 to 100, the life from 1 to 100 years and the currency three capital letters.
/// </summary>
public sealed class CreateIntragroupTransactionCommandValidator : AbstractValidator<CreateIntragroupTransactionCommand>
{
    private readonly ConsolidationMemberCheck _members;
    private readonly IRepository<ConsolidationGroup> _groups;
    private readonly IRepository<IntercompanyRelation> _relations;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateIntragroupTransactionCommandValidator"/> class.
    /// </summary>
    /// <param name="members">The member check.</param>
    /// <param name="groups">The group repository.</param>
    /// <param name="relations">The relation repository.</param>
    public CreateIntragroupTransactionCommandValidator(ConsolidationMemberCheck members, IRepository<ConsolidationGroup> groups, IRepository<IntercompanyRelation> relations)
    {
        _members = members;
        _groups = groups;
        _relations = relations;
        _ = RuleFor(c => c.RelationId)
            .MustAsync(IsRelationOfGroupAsync)
            .WithMessage(ConsolidationErrors.RelationInvalidMessage)
            .OverridePropertyName("relation_id");
        _ = RuleFor(c => c.SellerTenantId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The seller tenant id field is required.")
            .MustAsync(IsMemberAsync)
            .WithMessage(ConsolidationErrors.NotAMemberMessage)
            .OverridePropertyName("seller_tenant_id");
        _ = RuleFor(c => c.BuyerTenantId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The buyer tenant id field is required.")
            .Must((command, buyer) => buyer != command.SellerTenantId)
            .WithMessage("The buyer tenant id field and seller tenant id must be different.")
            .MustAsync(IsMemberAsync)
            .WithMessage(ConsolidationErrors.NotAMemberMessage)
            .OverridePropertyName("buyer_tenant_id");
        _ = RuleFor(c => c.AssetType)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The asset type field is required.")
            .Must(value => ConsolidationVocabulary.Has(ConsolidationVocabulary.AssetTypes, value))
            .WithMessage("The selected asset type is invalid.")
            .OverridePropertyName("asset_type");
        _ = RuleFor(c => c.Description)
            .MaximumLength(IntragroupTransaction.DescriptionMaxLength)
            .WithMessage("The description field must not be greater than 255 characters.")
            .OverridePropertyName("description");
        _ = RuleFor(c => c.TransactionDate)
            .NotNull()
            .WithMessage("The transaction date field is required.")
            .OverridePropertyName("transaction_date");
        _ = RuleFor(c => c.Currency)
            .Must(value => value is null || (value.Length == ConsolidationGroup.CurrencyLength && value.All(char.IsAsciiLetterUpper)))
            .WithMessage("The currency field format is invalid.")
            .OverridePropertyName("currency");
        AmountRule(c => c.SalePrice, "sale_price", "sale price");
        AmountRule(c => c.SellerCost, "seller_cost", "seller cost");
        AmountRule(c => c.MarginAmount, "margin_amount", "margin amount");
        PercentageRule(c => c.RemainingPercentage, "remaining_percentage", "remaining percentage");
        PercentageRule(c => c.OpeningRemainingPercentage, "opening_remaining_percentage", "opening remaining percentage");
        _ = RuleFor(c => c.UsefulLifeYears)
            .Must(value => value is null or (>= 1 and <= IntragroupTransaction.MaxUsefulLifeYears))
            .WithMessage("The useful life years field must be between 1 and 100.")
            .OverridePropertyName("useful_life_years");
        _ = RuleFor(c => c.AssetAccountId)
            .NotNull()
            .WithMessage("The asset account id field is required.")
            .OverridePropertyName("asset_account_id");
        _ = RuleFor(c => c.ProfitAccountId)
            .NotNull()
            .WithMessage("The profit account id field is required.")
            .OverridePropertyName("profit_account_id");
    }

    private static bool HasAtMostFourDecimals(decimal? value) =>
        value is not { } amount || decimal.Round(amount, IntragroupTransaction.Decimals, MidpointRounding.AwayFromZero) == amount;

    private void AmountRule(System.Linq.Expressions.Expression<Func<CreateIntragroupTransactionCommand, decimal?>> property, string key, string label) =>
        _ = RuleFor(property)
            .Must(HasAtMostFourDecimals)
            .WithMessage("The " + label + " field must have 0-4 decimal places.")
            .OverridePropertyName(key);

    private void PercentageRule(System.Linq.Expressions.Expression<Func<CreateIntragroupTransactionCommand, decimal?>> property, string key, string label) =>
        _ = RuleFor(property)
            .Cascade(CascadeMode.Stop)
            .Must(value => value is null or (>= 0m and <= 100m))
            .WithMessage("The " + label + " field must be between 0 and 100.")
            .Must(HasAtMostFourDecimals)
            .WithMessage("The " + label + " field must have 0-4 decimal places.")
            .OverridePropertyName(key);

    private Task<bool> IsMemberAsync(CreateIntragroupTransactionCommand command, Guid? tenantId, CancellationToken cancellationToken) =>
        _members.IsMemberOrGroupMissingAsync(command.GroupId, tenantId, cancellationToken);

    private async Task<bool> IsRelationOfGroupAsync(CreateIntragroupTransactionCommand command, Guid? relationId, CancellationToken cancellationToken) =>
        relationId is null
        || !await _groups.AnyAsync(g => g.Id == command.GroupId, cancellationToken).ConfigureAwait(false)
        || await _relations.AnyAsync(r => r.Id == relationId && r.GroupId == command.GroupId, cancellationToken).ConfigureAwait(false);
}

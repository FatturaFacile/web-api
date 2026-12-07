// <copyright file="CreateConsolidationAcquisitionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Validates <see cref="CreateConsolidationAcquisitionCommand"/> (Laravel "StoreConsolidationAcquisitionRequest"): the member belongs to
/// the group, the date and the net assets are required, the amounts have at most four decimals, the share is above 0 and up to 100, the
/// release years are required with the future charges and each of the at most 200 fair value adjustments is complete.
/// </summary>
public sealed class CreateConsolidationAcquisitionCommandValidator : AbstractValidator<CreateConsolidationAcquisitionCommand>
{
    /// <summary>
    /// The largest number of fair value adjustments.
    /// </summary>
    public const int MaxAdjustments = 200;

    private readonly ConsolidationMemberCheck _members;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateConsolidationAcquisitionCommandValidator"/> class.
    /// </summary>
    /// <param name="members">The member check.</param>
    public CreateConsolidationAcquisitionCommandValidator(ConsolidationMemberCheck members)
    {
        _members = members;
        _ = RuleFor(c => c.MemberTenantId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The member tenant id field is required.")
            .MustAsync(IsMemberAsync)
            .WithMessage(ConsolidationErrors.NotAMemberMessage)
            .OverridePropertyName("member_tenant_id");
        _ = RuleFor(c => c.AcquisitionDate)
            .NotNull()
            .WithMessage("The acquisition date field is required.")
            .OverridePropertyName("acquisition_date");
        _ = RuleFor(c => c.NetAssetsAtAcquisition)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The net assets at acquisition field is required.")
            .Must(HasAtMostFourDecimals)
            .WithMessage("The net assets at acquisition field must have 0-4 decimal places.")
            .OverridePropertyName("net_assets_at_acquisition");
        _ = RuleFor(c => c.Cost)
            .Must(HasAtMostFourDecimals)
            .WithMessage("The cost field must have 0-4 decimal places.")
            .OverridePropertyName("cost");
        _ = RuleFor(c => c.AcquiredPercentage)
            .Cascade(CascadeMode.Stop)
            .Must(value => value is null or > 0)
            .WithMessage("The acquired percentage field must be greater than 0.")
            .Must(value => value is null or <= ConsolidationMember.MaxPercentage)
            .WithMessage("The acquired percentage field must be less than or equal to 100.")
            .Must(HasAtMostFourDecimals)
            .WithMessage("The acquired percentage field must have 0-4 decimal places.")
            .OverridePropertyName("acquired_percentage");
        _ = RuleFor(c => c.ExpectedFutureCharges)
            .Cascade(CascadeMode.Stop)
            .Must(value => value is null or > 0)
            .WithMessage("The expected future charges field must be greater than 0.")
            .Must(HasAtMostFourDecimals)
            .WithMessage("The expected future charges field must have 0-4 decimal places.")
            .OverridePropertyName("expected_future_charges");
        _ = RuleFor(c => c.ProvisionReleaseYears)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .When(c => c.ExpectedFutureCharges is not null)
            .WithMessage("The provision release years field is required when expected future charges is present.")
            .Must(value => value is null or (>= 1 and <= ConsolidationAcquisition.MaxReleaseYears))
            .WithMessage("The provision release years field must be between 1 and 100.")
            .OverridePropertyName("provision_release_years");
        _ = RuleFor(c => c.InputCurrency)
            .Must(value => value is null || (value.Length == ConsolidationGroup.CurrencyLength && value.All(char.IsAsciiLetter)))
            .WithMessage("The input currency field must be 3 letters.")
            .OverridePropertyName("input_currency");
        _ = RuleFor(c => c.DeferredTaxRate)
            .Cascade(CascadeMode.Stop)
            .Must(value => value is null or (>= 0 and <= ConsolidationMember.MaxPercentage))
            .WithMessage("The deferred tax rate field must be between 0 and 100.")
            .Must(HasAtMostFourDecimals)
            .WithMessage("The deferred tax rate field must have 0-4 decimal places.")
            .OverridePropertyName("deferred_tax_rate");
        _ = RuleFor(c => c.FairValueAdjustments)
            .Must(rows => rows is null || rows.Count <= MaxAdjustments)
            .WithMessage("The fair value adjustments field must not have more than 200 items.")
            .OverridePropertyName("fair_value_adjustments");
        _ = When(c => c.FairValueAdjustments is { Count: > 0 and <= MaxAdjustments }, () =>
            RuleFor(c => c.FairValueAdjustments!).Custom(ValidateAdjustments));
    }

    private static bool HasAtMostFourDecimals(decimal? value) =>
        value is not { } amount || decimal.Round(amount, ConsolidationAcquisition.Decimals, MidpointRounding.AwayFromZero) == amount;

    private static string Key(int index, string field) =>
        "fair_value_adjustments." + index.ToString(CultureInfo.InvariantCulture) + "." + field;

    private static void ValidateAdjustments(IReadOnlyList<ConsolidationFairValueInput> rows, ValidationContext<CreateConsolidationAcquisitionCommand> context)
    {
        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            if (string.IsNullOrWhiteSpace(row.AccountCode))
            {
                context.AddFailure(Key(index, "account_code"), "The account code field is required.");
            }
            else if (row.AccountCode.Length > ConsolidationGroup.CodeMaxLength)
            {
                context.AddFailure(Key(index, "account_code"), "The account code field must not be greater than 40 characters.");
            }

            if (row.AccountName is { Length: > ConsolidationFairValueAdjustment.NameMaxLength })
            {
                context.AddFailure(Key(index, "account_name"), "The account name field must not be greater than 255 characters.");
            }

            if (!ConsolidationVocabulary.Has(ConsolidationVocabulary.AdjustmentAccountTypes, row.AccountType))
            {
                context.AddFailure(Key(index, "account_type"), row.AccountType is null ? "The account type field is required." : "The selected account type is invalid.");
            }

            ValidateAmount(row, index, context);
            if (row.UsefulLifeYears is < 1 or > ConsolidationFairValueAdjustment.MaxUsefulLifeYears)
            {
                context.AddFailure(Key(index, "useful_life_years"), "The useful life years field must be between 1 and 100.");
            }
        }
    }

    private static void ValidateAmount(ConsolidationFairValueInput row, int index, ValidationContext<CreateConsolidationAcquisitionCommand> context)
    {
        if (row.Amount is null)
        {
            context.AddFailure(Key(index, "amount"), "The amount field is required.");
        }
        else if (!HasAtMostFourDecimals(row.Amount))
        {
            context.AddFailure(Key(index, "amount"), "The amount field must have 0-4 decimal places.");
        }
    }

    private Task<bool> IsMemberAsync(CreateConsolidationAcquisitionCommand command, Guid? tenantId, CancellationToken cancellationToken) =>
        _members.IsMemberOrGroupMissingAsync(command.GroupId, tenantId, cancellationToken);
}

// <copyright file="LeaseContractRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.LeaseAccounting;
using FluentValidation.Results;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Validates the terms sent by the caller and writes them onto a lease.</summary>
public static class LeaseContractRules
{
    private const decimal MaxAmount = 999_999_999_999m;
    private const int MaxUsefulLife = 1200;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the required fields must be sent.</param>
    public static void Check(ICollection<ValidationFailure> failures, LeaseContractFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        CheckDescription(failures, body, required);
        CheckSchedule(failures, body, required);
        CheckMeasurement(failures, body);
    }

    /// <summary>Writes the fields that were sent onto the lease.</summary>
    /// <param name="contract">The lease.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(LeaseContract contract, LeaseContractFields body)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(body);
        ApplyDescription(contract, body);
        ApplyTerms(contract, body);
        ApplyMeasurement(contract, body);
        ApplyAccounts(contract, body);

        // Terms that do not apply are cleared: no escalation rate without an escalation.
        if (string.Equals(contract.EscalationType, LeaseCatalog.NoEscalation, StringComparison.Ordinal))
        {
            contract.EscalationRatePercent = 0m;
        }
    }

    private static void CheckDescription(ICollection<ValidationFailure> failures, LeaseContractFields body, Presence required)
    {
        ContractRules.Text(failures, "title", body.Title, required, 190);
        ContractRules.Text(failures, "lessor_name", body.LessorName, required, 190);
        ContractRules.OneOf(failures, "asset_class", body.AssetClass, required, LeaseCatalog.AssetClasses);
        ContractRules.Text(failures, "asset_description", body.AssetDescription, Presence.Optional, 2000);
        ContractRules.OneOf(failures, "accounting_standard", body.AccountingStandard, Presence.RequiredWhenSent, LeaseCatalog.Standards);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 4000);
    }

    private static void CheckSchedule(ICollection<ValidationFailure> failures, LeaseContractFields body, Presence required)
    {
        ContractRules.OneOf(failures, "currency", body.Currency, required, LeaseCatalog.Currencies);
        _ = ContractRules.Filled(failures, "commencement_date", body.CommencementDate, required);
        ClmValidation.Whole(failures, "term_months", body.TermMonths, required, 1, LeaseCatalog.MaxTermMonths);
        Amount(failures, "payment_amount", body.PaymentAmount, required, positive: true);
        ContractRules.OneOf(failures, "payment_frequency", body.PaymentFrequency, Presence.RequiredWhenSent, LeaseCatalog.Frequencies);
        ContractRules.OneOf(failures, "payment_timing", body.PaymentTiming, Presence.RequiredWhenSent, LeaseCatalog.Timings);
        ContractRules.OneOf(failures, "escalation_type", body.EscalationType, Presence.RequiredWhenSent, LeaseCatalog.EscalationTypes);
        Rate(failures, "escalation_rate_percent", body.EscalationRatePercent, Presence.Optional);
        Rate(failures, "incremental_borrowing_rate_percent", body.IncrementalBorrowingRatePercent, required);
    }

    private static void CheckMeasurement(ICollection<ValidationFailure> failures, LeaseContractFields body)
    {
        Amount(failures, "initial_direct_costs", body.InitialDirectCosts, Presence.RequiredWhenSent, positive: false);
        Amount(failures, "incentives_received", body.IncentivesReceived, Presence.RequiredWhenSent, positive: false);
        Amount(failures, "purchase_option_price", body.PurchaseOptionPrice, Presence.Optional, positive: false);
        _ = ContractRules.Filled(failures, "purchase_option_reasonably_certain", body.PurchaseOptionReasonablyCertain, Presence.RequiredWhenSent);
        ClmValidation.Whole(failures, "extension_months", body.ExtensionMonths, Presence.Optional, 1, LeaseCatalog.MaxTermMonths);
        _ = ContractRules.Filled(failures, "extension_reasonably_certain", body.ExtensionReasonablyCertain, Presence.RequiredWhenSent);
        ClmValidation.Whole(failures, "useful_life_months", body.UsefulLifeMonths, Presence.Optional, 1, MaxUsefulLife);
        ContractRules.OneOf(failures, "exemption", body.Exemption, Presence.RequiredWhenSent, LeaseCatalog.Exemptions);
        Amount(failures, "underlying_asset_value", body.UnderlyingAssetValue, Presence.Optional, positive: false);
    }

    private static void Amount(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value, Presence presence, bool positive)
    {
        ContractRules.Amount(failures, field, value, presence, 0m, MaxAmount, positive);
        Decimals(failures, field, value, 2);
    }

    private static void Rate(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value, Presence presence)
    {
        ContractRules.Amount(failures, field, value, presence, 0m, 100m);
        Decimals(failures, field, value, 6);
    }

    private static void Decimals(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value, int places)
    {
        if (value.Value is { } number && Math.Round(number, places, MidpointRounding.AwayFromZero) != number)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must have 0-{places.ToString(CultureInfo.InvariantCulture)} decimal places.");
        }
    }

    private static void ApplyDescription(LeaseContract contract, LeaseContractFields body)
    {
        contract.Title = body.Title.Or(contract.Title)!;
        contract.LessorName = body.LessorName.Or(contract.LessorName)!;
        contract.LessorContactId = body.LessorContactId.Or(contract.LessorContactId);
        contract.AssetClass = body.AssetClass.Or(contract.AssetClass)!;
        contract.AssetDescription = body.AssetDescription.Or(contract.AssetDescription);
        contract.FixedAssetId = body.FixedAssetId.Or(contract.FixedAssetId);
        contract.AccountingStandard = body.AccountingStandard.Or(contract.AccountingStandard)!;
        contract.Notes = body.Notes.Or(contract.Notes);
    }

    private static void ApplyTerms(LeaseContract contract, LeaseContractFields body)
    {
        contract.Currency = body.Currency.Or(contract.Currency)!;
        contract.CommencementDate = body.CommencementDate.Or(contract.CommencementDate) ?? contract.CommencementDate;
        contract.TermMonths = body.TermMonths.Or(contract.TermMonths) ?? contract.TermMonths;
        contract.PaymentAmount = body.PaymentAmount.Or(contract.PaymentAmount) ?? contract.PaymentAmount;
        contract.PaymentFrequency = body.PaymentFrequency.Or(contract.PaymentFrequency)!;
        contract.PaymentTiming = body.PaymentTiming.Or(contract.PaymentTiming)!;
        contract.EscalationType = body.EscalationType.Or(contract.EscalationType)!;
        contract.EscalationRatePercent = body.EscalationRatePercent.Or(contract.EscalationRatePercent) ?? 0m;
        contract.IncrementalBorrowingRatePercent = body.IncrementalBorrowingRatePercent.Or(contract.IncrementalBorrowingRatePercent) ?? contract.IncrementalBorrowingRatePercent;
    }

    private static void ApplyMeasurement(LeaseContract contract, LeaseContractFields body)
    {
        contract.InitialDirectCosts = body.InitialDirectCosts.Or(contract.InitialDirectCosts) ?? 0m;
        contract.IncentivesReceived = body.IncentivesReceived.Or(contract.IncentivesReceived) ?? 0m;
        contract.PurchaseOptionPrice = body.PurchaseOptionPrice.Or(contract.PurchaseOptionPrice);
        contract.PurchaseOptionReasonablyCertain = body.PurchaseOptionReasonablyCertain.Or(contract.PurchaseOptionReasonablyCertain) ?? false;
        contract.ExtensionMonths = body.ExtensionMonths.Or(contract.ExtensionMonths);
        contract.ExtensionReasonablyCertain = body.ExtensionReasonablyCertain.Or(contract.ExtensionReasonablyCertain) ?? false;
        contract.UsefulLifeMonths = body.UsefulLifeMonths.Or(contract.UsefulLifeMonths);
        contract.Exemption = body.Exemption.Or(contract.Exemption)!;
        contract.UnderlyingAssetValue = body.UnderlyingAssetValue.Or(contract.UnderlyingAssetValue);
    }

    private static void ApplyAccounts(LeaseContract contract, LeaseContractFields body)
    {
        contract.RouAssetAccountId = body.RouAssetAccountId.Or(contract.RouAssetAccountId);
        contract.AccumulatedDepreciationAccountId = body.AccumulatedDepreciationAccountId.Or(contract.AccumulatedDepreciationAccountId);
        contract.LeaseLiabilityAccountId = body.LeaseLiabilityAccountId.Or(contract.LeaseLiabilityAccountId);
        contract.InterestExpenseAccountId = body.InterestExpenseAccountId.Or(contract.InterestExpenseAccountId);
        contract.DepreciationExpenseAccountId = body.DepreciationExpenseAccountId.Or(contract.DepreciationExpenseAccountId);
    }
}

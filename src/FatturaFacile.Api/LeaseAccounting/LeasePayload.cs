// <copyright file="LeasePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.LeaseAccounting.Contracts;
using FluentValidation;

namespace FatturaFacile.Api.LeaseAccounting;

/// <summary>Reads the bodies of the lease endpoints, keeping the difference between a missing and a null field.</summary>
public static class LeasePayload
{
    /// <summary>Reads a new lease.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateLeaseCommand> CreateAsync(JsonElement body, IValidator<CreateLeaseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (CreateLeaseCommand)Terms(reader, body, new CreateLeaseCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a draft lease.</summary>
    /// <param name="id">The lease.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateLeaseCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateLeaseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (UpdateLeaseCommand)Terms(reader, body, new UpdateLeaseCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a remeasurement.</summary>
    /// <param name="id">The lease.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RemeasureLeaseCommand> RemeasureAsync(Guid id, JsonElement body, IValidator<RemeasureLeaseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RemeasureLeaseCommand
        {
            Id = id,
            EffectiveDate = reader.ReadDateOnly(body, "effective_date"),
            Reason = reader.ReadString(body, "reason"),
            NewPaymentAmount = reader.ReadDecimal(body, "new_payment_amount"),
            RemainingTermMonths = reader.ReadInt(body, "remaining_term_months"),
            NewDiscountRatePercent = reader.ReadDecimal(body, "new_discount_rate_percent"),
            PostJournal = reader.ReadBoolean(body, "post_journal"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static LeaseContractFields Terms(JsonFieldReader reader, JsonElement body, LeaseContractFields command) =>
        Accounts(reader, body, Measurement(reader, body, Description(reader, body, command)));

    private static LeaseContractFields Description(JsonFieldReader reader, JsonElement body, LeaseContractFields command) => command with
    {
        Title = reader.ReadString(body, "title"),
        LessorName = reader.ReadString(body, "lessor_name"),
        LessorContactId = reader.ReadGuid(body, "lessor_contact_id"),
        AssetClass = reader.ReadString(body, "asset_class"),
        AssetDescription = reader.ReadString(body, "asset_description"),
        FixedAssetId = reader.ReadGuid(body, "fixed_asset_id"),
        AccountingStandard = reader.ReadString(body, "accounting_standard"),
        Currency = reader.ReadString(body, "currency"),
        CommencementDate = reader.ReadDateOnly(body, "commencement_date"),
        TermMonths = reader.ReadInt(body, "term_months"),
        PaymentAmount = reader.ReadDecimal(body, "payment_amount"),
        PaymentFrequency = reader.ReadString(body, "payment_frequency"),
        PaymentTiming = reader.ReadString(body, "payment_timing"),
        EscalationType = reader.ReadString(body, "escalation_type"),
        EscalationRatePercent = reader.ReadDecimal(body, "escalation_rate_percent"),
        Notes = reader.ReadString(body, "notes"),
    };

    private static LeaseContractFields Measurement(JsonFieldReader reader, JsonElement body, LeaseContractFields command) => command with
    {
        IncrementalBorrowingRatePercent = reader.ReadDecimal(body, "incremental_borrowing_rate_percent"),
        InitialDirectCosts = reader.ReadDecimal(body, "initial_direct_costs"),
        IncentivesReceived = reader.ReadDecimal(body, "incentives_received"),
        PurchaseOptionPrice = reader.ReadDecimal(body, "purchase_option_price"),
        PurchaseOptionReasonablyCertain = reader.ReadBoolean(body, "purchase_option_reasonably_certain"),
        ExtensionMonths = reader.ReadInt(body, "extension_months"),
        ExtensionReasonablyCertain = reader.ReadBoolean(body, "extension_reasonably_certain"),
        UsefulLifeMonths = reader.ReadInt(body, "useful_life_months"),
        Exemption = reader.ReadString(body, "exemption"),
        UnderlyingAssetValue = reader.ReadDecimal(body, "underlying_asset_value"),
    };

    private static LeaseContractFields Accounts(JsonFieldReader reader, JsonElement body, LeaseContractFields command) => command with
    {
        RouAssetAccountId = reader.ReadGuid(body, "rou_asset_account_id"),
        AccumulatedDepreciationAccountId = reader.ReadGuid(body, "accumulated_depreciation_account_id"),
        LeaseLiabilityAccountId = reader.ReadGuid(body, "lease_liability_account_id"),
        InterestExpenseAccountId = reader.ReadGuid(body, "interest_expense_account_id"),
        DepreciationExpenseAccountId = reader.ReadGuid(body, "depreciation_expense_account_id"),
    };
}

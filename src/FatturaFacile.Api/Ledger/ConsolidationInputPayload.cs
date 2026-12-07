// <copyright file="ConsolidationInputPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Consolidation;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the JSON bodies of the inputs of a consolidation group: the group account mappings, the acquisitions with their fair value
/// adjustments, the goodwill impairments, the intragroup dividends and the intragroup transactions (Laravel "StoreConsolidationAccountMappingRequest",
/// "StoreConsolidationAcquisitionRequest", "StoreGoodwillImpairmentRequest", "StoreIntragroupDividendRequest" and "StoreIntragroupTransactionRequest"). JSON type mistakes are kept for the validation step.
/// </summary>
public static class ConsolidationInputPayload
{
    /// <summary>
    /// Reads the body of the creation of a group account mapping and validates it.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateConsolidationAccountMappingCommand> ReadAccountMappingAsync(Guid groupId, JsonElement body, IValidator<CreateConsolidationAccountMappingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateConsolidationAccountMappingCommand(groupId)
        {
            MemberTenantId = reader.ReadGuid(body, "member_tenant_id").Value,
            AccountId = reader.ReadGuid(body, "account_id").Value,
            GroupAccountCode = reader.ReadString(body, "group_account_code").Value,
            GroupAccountName = reader.ReadString(body, "group_account_name").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of the creation of an acquisition and validates it.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateConsolidationAcquisitionCommand> ReadAcquisitionAsync(Guid groupId, JsonElement body, IValidator<CreateConsolidationAcquisitionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateConsolidationAcquisitionCommand(groupId)
        {
            MemberTenantId = reader.ReadGuid(body, "member_tenant_id").Value,
            AcquisitionDate = reader.ReadDateOnly(body, "acquisition_date").Value,
            Cost = reader.ReadDecimal(body, "cost").Value,
            NetAssetsAtAcquisition = reader.ReadDecimal(body, "net_assets_at_acquisition").Value,
            AcquiredPercentage = reader.ReadDecimal(body, "acquired_percentage").Value,
            ExpectedFutureCharges = reader.ReadDecimal(body, "expected_future_charges").Value,
            ProvisionReleaseYears = reader.ReadInt(body, "provision_release_years").Value,
            InputCurrency = reader.ReadString(body, "input_currency").Value,
            RecogniseDeferredTax = reader.ReadBoolean(body, "recognise_deferred_tax").Value,
            DeferredTaxRate = reader.ReadDecimal(body, "deferred_tax_rate").Value,
            FairValueAdjustments = ReadAdjustments(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of the creation of a goodwill impairment and validates it.
    /// </summary>
    /// <param name="acquisitionId">The acquisition.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddGoodwillImpairmentCommand> ReadImpairmentAsync(Guid acquisitionId, JsonElement body, IValidator<AddGoodwillImpairmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddGoodwillImpairmentCommand(acquisitionId)
        {
            FiscalYear = reader.ReadInt(body, "fiscal_year").Value,
            Amount = reader.ReadDecimal(body, "amount").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of the creation of an intragroup dividend and validates it.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateIntragroupDividendCommand> ReadDividendAsync(Guid groupId, JsonElement body, IValidator<CreateIntragroupDividendCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateIntragroupDividendCommand(groupId)
        {
            PayerTenantId = reader.ReadGuid(body, "payer_tenant_id").Value,
            ReceiverTenantId = reader.ReadGuid(body, "receiver_tenant_id").Value,
            DividendDate = reader.ReadDateOnly(body, "dividend_date").Value,
            Amount = reader.ReadDecimal(body, "amount").Value,
            IncomeAccountId = reader.ReadGuid(body, "income_account_id").Value,
            EquityAccountId = reader.ReadGuid(body, "equity_account_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of the creation of an intragroup transaction and validates it. The currency is trimmed and capitalised first.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateIntragroupTransactionCommand> ReadTransactionAsync(Guid groupId, JsonElement body, IValidator<CreateIntragroupTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateIntragroupTransactionCommand(groupId)
        {
            RelationId = reader.ReadGuid(body, "relation_id").Value,
            SellerTenantId = reader.ReadGuid(body, "seller_tenant_id").Value,
            BuyerTenantId = reader.ReadGuid(body, "buyer_tenant_id").Value,
            AssetType = reader.ReadString(body, "asset_type").Value,
            Description = reader.ReadString(body, "description").Value,
            TransactionDate = reader.ReadDateOnly(body, "transaction_date").Value,
            Currency = reader.ReadString(body, "currency").Value?.Trim().ToUpperInvariant(),
            SalePrice = reader.ReadDecimal(body, "sale_price").Value,
            SellerCost = reader.ReadDecimal(body, "seller_cost").Value,
            MarginAmount = reader.ReadDecimal(body, "margin_amount").Value,
            RemainingPercentage = reader.ReadDecimal(body, "remaining_percentage").Value,
            OpeningRemainingPercentage = reader.ReadDecimal(body, "opening_remaining_percentage").Value,
            UsefulLifeYears = reader.ReadInt(body, "useful_life_years").Value,
            AssetAccountId = reader.ReadGuid(body, "asset_account_id").Value,
            ProfitAccountId = reader.ReadGuid(body, "profit_account_id").Value,
            DepreciationAccountId = reader.ReadGuid(body, "depreciation_account_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static IReadOnlyList<ConsolidationFairValueInput>? ReadAdjustments(JsonFieldReader reader, JsonElement body)
    {
        var array = reader.ReadArray(body, "fair_value_adjustments");
        if (array.Value is not { } elements)
        {
            return null;
        }

        var rows = new List<ConsolidationFairValueInput>(elements.Count);
        for (var index = 0; index < elements.Count; index++)
        {
            var prefix = "fair_value_adjustments." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var element = elements[index];
            rows.Add(new ConsolidationFairValueInput(
                reader.ReadString(element, "account_code", prefix + "account_code").Value,
                reader.ReadString(element, "account_name", prefix + "account_name").Value,
                reader.ReadString(element, "account_type", prefix + "account_type").Value,
                reader.ReadDecimal(element, "amount", prefix + "amount").Value,
                reader.ReadInt(element, "useful_life_years", prefix + "useful_life_years").Value));
        }

        return rows;
    }
}

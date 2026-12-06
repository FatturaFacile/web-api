// <copyright file="ProcurementSettingsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Settings;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the update of the procurement settings: the tolerances, the clearing account, the budget policy, the purchase
/// suggestion switches and the non-conformance penalties.
/// </summary>
public sealed class ProcurementSettingsPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ProcurementSettingsInput _input;

    private ProcurementSettingsPayload(JsonFieldReader reader, ProcurementSettingsInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static ProcurementSettingsPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new ProcurementSettingsInput
        {
            OverReceiptTolerancePercent = reader.ReadDecimal(body, "over_receipt_tolerance_percent"),
            UnderReceiptTolerancePercent = reader.ReadDecimal(body, "under_receipt_tolerance_percent"),
            PriceTolerancePercent = reader.ReadDecimal(body, "price_tolerance_percent"),
            PriceToleranceAmount = reader.ReadDecimal(body, "price_tolerance_amount"),
            BlockInvoiceOnMismatch = reader.ReadBoolean(body, "block_invoice_on_mismatch"),
            LandedCostClearingAccountCode = reader.ReadString(body, "landed_cost_clearing_account_code"),
            BudgetEnforcementPolicy = reader.ReadString(body, "budget_enforcement_policy"),
            AutoGeneratePurchaseSuggestions = reader.ReadBoolean(body, "auto_generate_purchase_suggestions"),
            AutoConvertSuggestionsToDraftPo = reader.ReadBoolean(body, "auto_convert_suggestions_to_draft_po"),
            UseForecastDemand = reader.ReadBoolean(body, "use_forecast_demand"),
            ForecastExtraCoverDays = reader.ReadInt(body, "forecast_extra_cover_days"),
            NcrPenaltyMinor = reader.ReadInt(body, "ncr_penalty_minor"),
            NcrPenaltyMajor = reader.ReadInt(body, "ncr_penalty_major"),
            NcrPenaltyCritical = reader.ReadInt(body, "ncr_penalty_critical"),
        };
        return new ProcurementSettingsPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateProcurementSettingsCommand> EnsureAsync(IValidator<UpdateProcurementSettingsCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new UpdateProcurementSettingsCommand(_input), validator, cancellationToken);
}

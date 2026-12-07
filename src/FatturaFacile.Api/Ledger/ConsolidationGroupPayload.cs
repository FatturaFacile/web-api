// <copyright file="ConsolidationGroupPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Consolidation;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the JSON body of the creation and the change of a consolidation group (Laravel "StoreConsolidationGroupRequest" and
/// "UpdateConsolidationGroupRequest"). A field that is absent stays absent, an explicit null is kept and JSON type mistakes are kept for the
/// validation step.
/// </summary>
public static class ConsolidationGroupPayload
{
    /// <summary>
    /// Reads the body of a creation or a change and validates it.
    /// </summary>
    /// <param name="id">The group to change, or <see langword="null"/> to create one.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveConsolidationGroupCommand> ReadSaveAsync(Guid? id, JsonElement body, IValidator<SaveConsolidationGroupCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveConsolidationGroupCommand(id)
        {
            Name = reader.ReadString(body, "name"),
            GroupCurrency = reader.ReadString(body, "group_currency"),
            TranslationReserveCode = reader.ReadString(body, "translation_reserve_code"),
            ConsolidationDifferenceCode = reader.ReadString(body, "consolidation_difference_code"),
            EquityMethodResultCode = reader.ReadString(body, "equity_method_result_code"),
            EquityMethodReserveCode = reader.ReadString(body, "equity_method_reserve_code"),
            EliminationDifferencePolicy = reader.ReadString(body, "elimination_difference_policy"),
            GoodwillMethod = reader.ReadString(body, "goodwill_method"),
            GoodwillAmortisationYears = reader.ReadInt(body, "goodwill_amortisation_years"),
            RequireAccountMapping = reader.ReadBoolean(body, "require_account_mapping"),
            SyntheticAccounts = reader.ReadStringMap(body, "synthetic_accounts"),
            DeferredTaxOnUnrealisedProfit = reader.ReadBoolean(body, "deferred_tax_on_unrealised_profit"),
            UnrealisedProfitTaxRate = reader.ReadDecimal(body, "unrealised_profit_tax_rate"),
            FairValueFirstYearRule = reader.ReadString(body, "fair_value_first_year_rule"),
            NegativeGoodwillTreatment = reader.ReadString(body, "negative_goodwill_treatment"),
            GoodwillTranslation = reader.ReadString(body, "goodwill_translation"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}

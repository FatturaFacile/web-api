// <copyright file="FxContractRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.FxHedging;
using FluentValidation.Results;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>The rules of the fields of an FX derivative contract (Laravel "SaveFxContractRequest").</summary>
public static class FxContractRules
{
    private const int CodeMaxLength = 40;
    private const int CounterpartyMaxLength = 160;
    private const int HedgedItemMaxLength = 255;
    private const int DocumentationMaxLength = 5000;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="presence">Required on creation; required when sent on a change.</param>
    public static void Check(ICollection<ValidationFailure> failures, ContractFields body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "contract_code", body.ContractCode, Presence.Optional, CodeMaxLength);
        ContractRules.Text(failures, "bank_counterparty_name", body.BankCounterpartyName, Presence.Optional, CounterpartyMaxLength);
        ContractRules.OneOf(failures, "instrument_type", body.InstrumentType, presence, FxInstrumentTypes.All);
        ContractRules.OneOf(failures, "hedge_purpose", body.HedgePurpose, presence, FxHedgePurposes.All);
        FxRules.CurrencyCode(failures, "buy_currency", body.BuyCurrency, presence);
        FxRules.CurrencyCode(failures, "sell_currency", body.SellCurrency, presence);
        FxRules.Different(failures, "sell_currency", "buy_currency", body.SellCurrency, body.BuyCurrency);
        ContractRules.Amount(failures, "notional_amount", body.NotionalAmount, presence, min: 0m, max: null, minExclusive: true);
        ContractRules.Amount(failures, "forward_strike_rate", body.ForwardStrikeRate, Presence.Optional, min: 0m, max: null, minExclusive: true);
        ContractRules.Amount(failures, "spot_rate_at_inception", body.SpotRateAtInception, Presence.Optional, min: 0m, max: null, minExclusive: true);
        ContractRules.Amount(failures, "option_cap_rate", body.OptionCapRate, Presence.Optional, min: 0m, max: null, minExclusive: true);
        ContractRules.Amount(failures, "option_floor_rate", body.OptionFloorRate, Presence.Optional, min: 0m, max: null, minExclusive: true);
        _ = ContractRules.Filled(failures, "trade_date", body.TradeDate, presence);
        _ = ContractRules.Filled(failures, "value_date", body.ValueDate, presence);
        _ = ContractRules.Filled(failures, "maturity_date", body.MaturityDate, presence);
        ClmValidation.NotBefore(failures, "value_date", body.ValueDate.Value, body.TradeDate.Value, "trade_date");
        ClmValidation.NotBefore(failures, "maturity_date", body.MaturityDate.Value, body.ValueDate.Value, "value_date");
        ContractRules.Text(failures, "hedged_item_description", body.HedgedItemDescription, Presence.Optional, HedgedItemMaxLength);
        ContractRules.Text(failures, "hedge_documentation", body.HedgeDocumentation, Presence.Optional, DocumentationMaxLength);
    }
}

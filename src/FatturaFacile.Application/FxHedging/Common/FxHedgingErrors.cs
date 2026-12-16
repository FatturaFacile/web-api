// <copyright file="FxHedgingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>The business errors of the FX hedging module (Laravel "FxHedgingException").</summary>
public static class FxHedgingErrors
{
    /// <summary>No company is active.</summary>
    /// <returns>The error.</returns>
    public static ForbiddenAccessException TenantMissing() => new("fx_hedging_tenant_missing", "No company is active.");

    /// <summary>The jurisdiction of the company has no rule set.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException UnsupportedJurisdiction(string jurisdiction) =>
        new("fx_hedging_unsupported_jurisdiction", "No rule set for the jurisdiction " + jurisdiction + " (CH and IT are supported).", Parameter("jurisdiction", jurisdiction));

    /// <summary>The contract does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ContractNotFound() => new("fx_hedging_contract_not_found", "Contract not found.", parameters: null);

    /// <summary>The market rate does not exist or is a read-only baseline row.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException RateNotFound() => new("fx_hedging_rate_not_found", "Rate not found.", parameters: null);

    /// <summary>The ledger account does not exist.</summary>
    /// <param name="role">The role the account was meant for.</param>
    /// <returns>The error.</returns>
    public static EntityNotFoundException AccountNotFound(string role) =>
        new("fx_hedging_account_not_found", "Ledger account not found.", Parameter("role", role));

    /// <summary>The company does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CompanyNotFound() => new("fx_hedging_company_not_found", "Company not found.", parameters: null);

    /// <summary>The contract code is already used.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The error.</returns>
    public static ConflictException ContractCodeTaken(string code) =>
        new("fx_hedging_contract_code_taken", "The contract code " + code + " is already in use.", Parameter("code", code));

    /// <summary>Only a draft contract can be changed.</summary>
    /// <param name="status">The status of the contract.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ContractNotEditable(string status) =>
        new("fx_hedging_contract_not_editable", "Only a draft contract can be changed.", Parameter("status", status));

    /// <summary>Only a draft contract can be activated.</summary>
    /// <param name="status">The status of the contract.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ContractNotDraft(string status) =>
        new("fx_hedging_contract_not_draft", "Only a draft contract can be activated.", Parameter("status", status));

    /// <summary>A hedge needs the description of the hedged item before activation.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException HedgeDocumentationRequired() =>
        new("fx_hedging_hedge_documentation_required", "A hedge needs the description of the hedged item before activation.");

    /// <summary>The contract cannot be cancelled in its status.</summary>
    /// <param name="status">The status of the contract.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ContractNotCancellable(string status) =>
        new("fx_hedging_contract_not_cancellable", "The contract cannot be cancelled in status " + status + ".", Parameter("status", status));

    /// <summary>The contract has settlements and cannot be cancelled.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ContractHasSettlements() =>
        new("fx_hedging_contract_has_settlements", "The contract has settlements and cannot be cancelled.");

    /// <summary>The contract is not matured or not open.</summary>
    /// <param name="status">The status of the contract.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ContractNotExpirable(string status) =>
        new("fx_hedging_contract_not_expirable", "The contract is not matured or not open.", Parameter("status", status));

    /// <summary>The buy and the sell currency are the same.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException CurrenciesMustDiffer() =>
        new("fx_hedging_currencies_must_differ", "Buy and sell currency must differ.");

    /// <summary>The trade, value and maturity dates are not in order.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ContractDatesInvalid() =>
        new("fx_hedging_contract_dates_invalid", "Trade, value and maturity dates must be in order.");

    /// <summary>The notional is not positive.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NotionalNotPositive() =>
        new("fx_hedging_notional_not_positive", "The notional must be positive.");

    /// <summary>The cap and floor of a collar are missing or inverted.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException CollarBoundsInvalid() =>
        new("fx_hedging_collar_bounds_invalid", "A collar needs a cap and a floor, with the cap not below the floor.");

    /// <summary>A swap has no spot rate at inception.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException SwapNeedsSpot() =>
        new("fx_hedging_swap_needs_spot", "A swap needs the spot rate at inception.");

    /// <summary>No positive contract rate can be derived.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException StrikeRequired() =>
        new("fx_hedging_strike_required", "A positive contract rate is required.");

    /// <summary>The base and the quote currency of a rate are the same.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException RateSameCurrency() =>
        new("fx_hedging_rate_same_currency", "Base and quote currency must differ.");

    /// <summary>The rate is not positive.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException RateNotPositive() =>
        new("fx_hedging_rate_not_positive", "The rate must be positive.");

    /// <summary>The source has no importable fixing.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException RateSourceNotImportable() =>
        new("fx_hedging_rate_source_not_importable", "Only the ECB and SNB fixings can be imported.");

    private static Dictionary<string, object?> Parameter(string name, string value) =>
        new(StringComparer.Ordinal) { [name] = value };
}

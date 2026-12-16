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

    /// <summary>The allocation does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException AllocationNotFound() => new("fx_hedging_allocation_not_found", "Allocation not found.", parameters: null);

    /// <summary>The accounting entry does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException EntryNotFound() => new("fx_hedging_entry_not_found", "Accounting entry not found.", parameters: null);

    /// <summary>The invoice or order does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ItemNotFound() => new("fx_hedging_item_not_found", "Invoice or order not found.", parameters: null);

    /// <summary>The invoice or order has nothing open.</summary>
    /// <param name="reference">The number of the document.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ItemNotOpen(string reference) =>
        new("fx_hedging_item_not_open", "The document " + reference + " has no open amount.", Parameter("reference", reference));

    /// <summary>The contract cannot be valued in its status.</summary>
    /// <param name="status">The status of the contract.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ContractNotValuable(string status) =>
        new("fx_hedging_contract_not_valuable", "Only an active contract can be valued.", Parameter("status", status));

    /// <summary>The whole notional of the contract is settled.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ContractFullySettled() =>
        new("fx_hedging_contract_fully_settled", "The contract is settled in full.");

    /// <summary>No rate is stored for the pair on the day.</summary>
    /// <param name="pair">The pair, as BASE/QUOTE.</param>
    /// <param name="date">The day.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException RateUnavailable(string pair, string date) =>
        new("fx_hedging_rate_unavailable", "No rate for " + pair + " on " + date + ".", Parameters(("pair", pair), ("date", date)));

    /// <summary>The roles the entry needs have no ledger account.</summary>
    /// <param name="roles">The roles without an account, comma separated.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException AccountMappingMissing(string roles) =>
        new("fx_hedging_account_mapping_missing", "Map a ledger account to the roles: " + roles + ".", Parameter("roles", roles));

    /// <summary>The contract cannot receive allocations in its status.</summary>
    /// <param name="status">The status of the contract.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ContractNotAllocatable(string status) =>
        new("fx_hedging_contract_not_allocatable", "Only an active contract can be allocated.", Parameter("status", status));

    /// <summary>A speculative derivative has no hedged item.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException SpeculativeCannotBeAllocated() =>
        new("fx_hedging_speculative_cannot_be_allocated", "A speculative derivative cannot be allocated to a hedged item.");

    /// <summary>The amount to allocate is not positive.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException AllocationAmountInvalid() =>
        new("fx_hedging_allocation_amount_invalid", "The amount to allocate must be positive.");

    /// <summary>The currency of the document is not the one the contract hedges.</summary>
    /// <param name="expected">The currency the contract hedges.</param>
    /// <param name="actual">The currency of the document.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ItemCurrencyMismatch(string expected, string actual) =>
        new("fx_hedging_item_currency_mismatch", "The document must be in " + expected + ", not " + actual + ".", Parameters(("expected", expected), ("actual", actual)));

    /// <summary>The amount exceeds what is open on the document.</summary>
    /// <param name="open">The open amount.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException AllocationExceedsItem(string open) =>
        new("fx_hedging_allocation_exceeds_item", "The amount exceeds the open amount of the document (" + open + ").", Parameter("open", open));

    /// <summary>The amount exceeds the free notional of the contract.</summary>
    /// <param name="free">The free notional.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException AllocationExceedsContract(string free) =>
        new("fx_hedging_allocation_exceeds_contract", "The amount exceeds the free notional of the contract (" + free + ").", Parameter("free", free));

    /// <summary>The allocation is not open.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException AllocationNotOpen() =>
        new("fx_hedging_allocation_not_open", "The allocation is not open.");

    /// <summary>The contract cannot be settled in its status.</summary>
    /// <param name="status">The status of the contract.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ContractNotSettleable(string status) =>
        new("fx_hedging_contract_not_settleable", "Only an active contract can be settled.", Parameter("status", status));

    /// <summary>The amount to settle is not positive or exceeds what is left of the allocation.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException SettlementAmountInvalid() =>
        new("fx_hedging_settlement_amount_invalid", "The settlement amount is not valid.");

    /// <summary>The settlement exceeds the notional that is left.</summary>
    /// <param name="remaining">The notional left.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException SettlementExceedsContract(string remaining) =>
        new("fx_hedging_settlement_exceeds_contract", "The settlement exceeds the notional left (" + remaining + ").", Parameter("remaining", remaining));

    /// <summary>The debits and credits of an entry differ.</summary>
    /// <param name="debit">The total of the debits.</param>
    /// <param name="credit">The total of the credits.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException EntryNotBalanced(string debit, string credit) =>
        new("fx_hedging_entry_not_balanced", "The entry is not balanced: debit " + debit + ", credit " + credit + ".", Parameters(("debit", debit), ("credit", credit)));

    /// <summary>The securities position does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException HoldingNotFound() => new("fx_hedging_holding_not_found", "Position not found.", parameters: null);

    /// <summary>Some of the positions a revaluation names do not exist or are closed.</summary>
    /// <param name="ids">The identifiers, comma separated.</param>
    /// <returns>The error.</returns>
    public static EntityNotFoundException HoldingsNotFound(string ids) =>
        new("fx_hedging_holdings_not_found", "Open positions not found: " + ids + ".", Parameter("ids", ids));

    /// <summary>The ISIN is not valid.</summary>
    /// <param name="isin">The ISIN.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException IsinInvalid(string isin) =>
        new("fx_hedging_isin_invalid", "The ISIN " + isin + " is not valid.", Parameter("isin", isin));

    /// <summary>The bank account does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException BankAccountNotFound() => new("fx_hedging_bank_account_not_found", "Bank account not found.", parameters: null);

    /// <summary>A purchase or a sale needs a quantity and a price.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException QuantityAndPriceRequired() =>
        new("fx_hedging_quantity_and_price_required", "A positive quantity and a price are required.");

    /// <summary>The quantity exceeds what the position holds.</summary>
    /// <param name="held">The quantity held.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException QuantityExceedsHolding(string held) =>
        new("fx_hedging_quantity_exceeds_holding", "The quantity exceeds the position (" + held + ").", Parameter("held", held));

    /// <summary>A coupon needs a positive amount.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException CouponAmountRequired() =>
        new("fx_hedging_coupon_amount_required", "A coupon needs a positive amount.");

    /// <summary>The position is closed.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException HoldingClosed() => new("fx_hedging_holding_closed", "The position is closed.");

    /// <summary>The movement needs a price.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException PriceRequired() => new("fx_hedging_price_required", "A price is required.");

    /// <summary>The cash pool does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException PoolNotFound() => new("fx_hedging_pool_not_found", "Cash pool not found.", parameters: null);

    /// <summary>The pool code is already used.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The error.</returns>
    public static ConflictException PoolCodeTaken(string code) =>
        new("fx_hedging_pool_code_taken", "The pool code " + code + " is already in use.", Parameter("code", code));

    /// <summary>The pool is closed.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException PoolClosed() => new("fx_hedging_pool_closed", "The cash pool is closed.");

    /// <summary>The currency of a pool with movements cannot change.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException PoolCurrencyLocked() =>
        new("fx_hedging_pool_currency_locked", "The currency of a pool with movements cannot change.");

    /// <summary>The pool cannot be activated in its status.</summary>
    /// <param name="status">The status of the pool.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException PoolNotActivatable(string status) =>
        new("fx_hedging_pool_not_activatable", "Only a draft or suspended pool can be activated.", Parameter("status", status));

    /// <summary>The pool has no active participant.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException PoolWithoutParticipants() =>
        new("fx_hedging_pool_without_participants", "The pool needs at least one active participant.");

    /// <summary>The activation is blocked by participant rates outside the safe harbour.</summary>
    /// <param name="participants">The number of participants in breach.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException SafeHarbourBreachBlocked(int participants) =>
        new(
            "fx_hedging_safe_harbour_breach_blocked",
            "The activation is blocked: " + participants.ToString(System.Globalization.CultureInfo.InvariantCulture) + " participant(s) have a rate outside the safe harbour.",
            Parameter("participants", participants.ToString(System.Globalization.CultureInfo.InvariantCulture)));

    /// <summary>A target balancing pool needs a target that is not negative.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException TargetBalanceInvalid() =>
        new("fx_hedging_target_balance_invalid", "The target balance cannot be negative.");

    /// <summary>The master account is not in the currency of the pool.</summary>
    /// <param name="expected">The currency of the pool.</param>
    /// <param name="actual">The currency of the account.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException HeaderCurrencyMismatch(string expected, string actual) =>
        new("fx_hedging_header_currency_mismatch", "The master account must be in " + expected + ", not " + actual + ".", Parameters(("expected", expected), ("actual", actual)));

    /// <summary>The participant does not exist in the pool.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ParticipantNotFound() => new("fx_hedging_participant_not_found", "Participant not found.", parameters: null);

    /// <summary>The account of a participant is not in the currency of the pool.</summary>
    /// <param name="expected">The currency of the pool.</param>
    /// <param name="actual">The currency of the account.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ParticipantCurrencyMismatch(string expected, string actual) =>
        new("fx_hedging_participant_currency_mismatch", "The account must be in " + expected + ", not " + actual + ".", Parameters(("expected", expected), ("actual", actual)));

    /// <summary>The master account cannot be a participant.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ParticipantIsMasterAccount() =>
        new("fx_hedging_participant_is_master_account", "The master account of the pool cannot be a participant.");

    /// <summary>The account is already a participant of the pool.</summary>
    /// <returns>The error.</returns>
    public static ConflictException ParticipantAlreadyInPool() =>
        new("fx_hedging_participant_already_in_pool", "The account already takes part in the pool.");

    /// <summary>The floor of a participant is above its ceiling.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ParticipantBandInvalid() =>
        new("fx_hedging_participant_band_invalid", "The floor cannot be above the ceiling.");

    /// <summary>A participant with movements cannot be removed.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ParticipantHasHistory() =>
        new("fx_hedging_participant_has_history", "The participant has history: deactivate it instead.");

    /// <summary>The pool must be active for the sweep.</summary>
    /// <param name="status">The status of the pool.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException PoolNotActive(string status) =>
        new("fx_hedging_pool_not_active", "The pool is not active (" + status + ").", Parameter("status", status));

    /// <summary>The sweep of the day was already executed.</summary>
    /// <param name="date">The day.</param>
    /// <returns>The error.</returns>
    public static ConflictException SweepAlreadyExecuted(string date) =>
        new("fx_hedging_sweep_already_executed", "The sweep of " + date + " was already executed.", Parameter("date", date));

    /// <summary>A movement is dated after the day of the sweep.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException SweepBeforeLastMovement() =>
        new("fx_hedging_sweep_date_before_last_movement", "The sweep cannot be dated before the last movement of the intercompany accounts.");

    /// <summary>The liquidation of the quarter was already posted.</summary>
    /// <returns>The error.</returns>
    public static ConflictException LiquidationAlreadyPosted() =>
        new("fx_hedging_liquidation_already_posted", "The quarter was already liquidated.");

    /// <summary>A movement is dated after the end of the quarter.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException LiquidationBeforeLastMovement() =>
        new("fx_hedging_liquidation_before_last_movement", "The quarter cannot be liquidated: the intercompany accounts have later movements.");

    /// <summary>No participant has interest in the quarter.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException LiquidationNothingToSettle() =>
        new("fx_hedging_liquidation_nothing_to_settle", "There is no interest to liquidate in the quarter.");

    /// <summary>A participant has no ledger account for its intercompany current account.</summary>
    /// <param name="participant">The participant.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException IntercompanyAccountMissing(string participant) =>
        new("fx_hedging_intercompany_account_missing", "Participant " + participant + " has no ledger account for the intercompany current account.", Parameter("participant", participant));

    private static Dictionary<string, object?> Parameter(string name, string value) =>
        new(StringComparer.Ordinal) { [name] = value };

    private static Dictionary<string, object?> Parameters(params (string Name, string Value)[] values) =>
        values.ToDictionary(v => v.Name, v => (object?)v.Value, StringComparer.Ordinal);
}

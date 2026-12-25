// <copyright file="TransferPricingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The refusals of the transfer pricing module; the codes are those of the "tp.error" keys of the frontend.</summary>
public static class TransferPricingErrors
{
    /// <summary>The agreement or its contract file does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException AgreementNotFound() => new("agreement_not_found", "Agreement not found.", parameters: null);

    /// <summary>The benchmark study does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException CorridorNotFound() => new("no_corridor", "Benchmark study not found.", parameters: null);

    /// <summary>The agreement recharges no shared cost center.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException SharedCentersRequired() =>
        new("shared_centers_required", "Select at least one shared cost center before activating the agreement.");

    /// <summary>The run does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException RunNotFound() => new("run_not_found", "Allocation run not found.", parameters: null);

    /// <summary>A run without agreements.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException AgreementsRequired() => new("agreements_required", "Select at least one active agreement.");

    /// <summary>The agreements use different drivers.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException MixedDrivers() => new("mixed_drivers", "The agreements of a run must use the same allocation driver.");

    /// <summary>An agreement without a positive driver value.</summary>
    /// <param name="contract">The contract code.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException DriverValueMissing(string contract) =>
        ForContract("driver_value_missing", $"The driver value of agreement {contract} is missing or not positive.", contract);

    /// <summary>An agreement whose driver was not certified.</summary>
    /// <param name="contract">The contract code.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException DriverNotCertified(string contract) =>
        ForContract("driver_not_certified", $"The driver of agreement {contract} is not certified.", contract);

    /// <summary>A custom key that does not add up.</summary>
    /// <param name="sum">The sum.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException CustomKeyNot100(decimal sum) => new(
        "custom_key_not_100",
        $"The custom key must add up to 100.00%, not {RunAmounts.Format(sum)}%.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["sum"] = RunAmounts.Format(sum) });

    /// <summary>An agreement that is not active.</summary>
    /// <param name="contract">The contract code.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException AgreementNotActive(string contract) =>
        ForContract("agreement_not_active", $"Agreement {contract} is not active.", contract);

    /// <summary>A period outside the validity of an agreement.</summary>
    /// <param name="contract">The contract code.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException PeriodNotCovered(string contract) =>
        ForContract("agreement_period_not_covered", $"The period is not covered by the validity of agreement {contract}.", contract);

    /// <summary>An agreement in another currency than the run.</summary>
    /// <param name="contract">The contract code.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException CurrencyMismatch(string contract) =>
        ForContract("currency_mismatch", $"Agreement {contract} has another currency than the run.", contract);

    /// <summary>An agreement without a verified benefit test.</summary>
    /// <param name="contract">The contract code.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException BenefitTestNotVerified(string contract) =>
        ForContract("benefit_test_not_verified", $"The benefit test of agreement {contract} is not verified.", contract);

    /// <summary>A recipient without an intercompany party link.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException PartyLinkMissing() =>
        new("party_link_missing", "The intercompany party link between provider and recipient is missing.");

    /// <summary>A mirrored invoice that could not be booked.</summary>
    /// <param name="contract">The contract code.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException MirrorFailed(string contract) =>
        ForContract("mirror_failed", $"The mirrored invoice of agreement {contract} could not be booked.", contract);

    /// <summary>A user without access to an entity of the recharge.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException Forbidden() => new("forbidden", "You do not have access to every entity of this recharge.");

    /// <summary>A run with nothing to invoice.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException RunEmpty() => new("run_empty", "The run has no amount to invoice.");

    /// <summary>A run that can no longer be changed.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException RunNotEditable() => new("run_not_editable", "The run can no longer be changed.");

    /// <summary>An approval of a run that is not simulated.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException RunNotSimulated() => new("run_not_simulated", "Only a simulated run can be approved.");

    /// <summary>A reclassification of a cost that is not part of the run.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException SourceNotInRun() => new("source_not_in_run", "The cost is not part of the run.");

    /// <summary>A cost that another approved run already recharged.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException CostAlreadyCharged() =>
        new("cost_already_charged", "Some costs were already recharged by another run: recalculate the run before approving it.");

    /// <summary>A true-down without an invoice of the year.</summary>
    /// <param name="contract">The contract code.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException NoInvoiceToCredit(string contract) =>
        ForContract("no_invoice_to_credit", $"There is no invoice to credit for agreement {contract}.", contract);

    /// <summary>A delete of an agreement that runs used.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException AgreementInUse() =>
        new("agreement_in_use", "The agreement is used by at least one run and cannot be deleted.");

    /// <summary>A change of a shared reference study.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException GlobalReadOnly() => new("global_read_only", "The shared reference studies are read-only.");

    /// <summary>The dossier does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException DossierNotFound() => new("dossier_not_found", "Dossier not found.", parameters: null);

    /// <summary>A locked dossier is never rebuilt.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException DossierLocked() => new("dossier_locked", "The dossier is locked and cannot be regenerated.");

    /// <summary>A fiscal year without invoiced runs.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NoLedgerData() => new("no_ledger_data", "There is no invoiced run for the requested year.");

    /// <summary>Unknown export format or section.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException InvalidExport() => new("invalid_export", "Invalid export format or section.");

    /// <summary>The margin is already on the median.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NoAdjustmentNeeded() =>
        new("no_adjustment_needed", "No adjustment needed: the margin is already on the median.");

    /// <summary>A year has one year-end adjustment per agreement.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException AdjustmentExists() =>
        new("adjustment_exists", "A year-end adjustment already exists for this agreement.");

    private static BusinessRuleViolationException ForContract(string code, string message, string contract) =>
        new(code, message, new Dictionary<string, object?>(StringComparer.Ordinal) { ["contract"] = contract });
}

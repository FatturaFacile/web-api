// <copyright file="TaxPaymentErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>The business errors of the tax payment compliance module.</summary>
public static class TaxPaymentErrors
{
    /// <summary>The delegation does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException F24NotFound() =>
        new("tax_payments_f24_not_found", "The F24 delegation does not exist.", parameters: null);

    /// <summary>The delegation was exported and cannot change.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException F24NotEditable(string status) =>
        new("tax_payments_f24_not_editable", "The F24 delegation can no longer be edited.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Neither the request nor the profile has a fiscal code.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ProfileMissing() =>
        new("tax_payments_profile_missing", "Complete the taxpayer profile with the fiscal code.");

    /// <summary>The credit does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException CreditNotFound() =>
        new("tax_payments_credit_not_found", "The tax credit does not exist.", parameters: null);

    /// <summary>The credit has not enough residual amount.</summary>
    /// <param name="requested">The requested amount.</param>
    /// <param name="available">The available amount.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException CreditInsufficient(decimal requested, decimal available) =>
        new(
            "tax_payments_credit_insufficient",
            "The residual tax credit is not enough.",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["requested"] = requested.ToString("0.00", CultureInfo.InvariantCulture),
                ["available"] = available.ToString("0.00", CultureInfo.InvariantCulture),
            });

    /// <summary>An F24 line uses the credit.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException CreditInUse() =>
        new("tax_payments_credit_in_use", "The tax credit is used by an F24 delegation and cannot be deleted.");

    /// <summary>There is nothing to compile for the period.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NothingToCompile() =>
        new("tax_payments_nothing_to_compile", "There is nothing to compile for the period.");

    /// <summary>Validate the F24 delegation before exporting it.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException F24NotValidated() =>
        new("tax_payments_f24_not_validated", "Validate the F24 delegation before exporting it.");

    /// <summary>The F24 delegation is already paid.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException F24AlreadyReconciled() =>
        new("tax_payments_f24_already_reconciled", "The F24 delegation is already paid.");

    /// <summary>The F24 delegation has failed checks.</summary>
    /// <param name="count">The count.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException F24ValidationFailed(int count) =>
        new("tax_payments_f24_validation_failed", "The F24 delegation has failed checks.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = count });

    /// <summary>Export the F24 delegation first.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException F24NotExported() =>
        new("tax_payments_f24_not_exported", "Export the F24 delegation first.");

    /// <summary>The file is not available.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException FileUnavailable() =>
        new("tax_payments_f24_file_unavailable", "The file is not available.", parameters: null);

    /// <summary>The protocol number and the payment date are required.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException QuietanzaIncomplete() =>
        new("tax_payments_quietanza_incomplete", "The protocol number and the payment date are required.");

    /// <summary>The payment is not late.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException RavvedimentoNotLate() =>
        new("tax_payments_ravvedimento_not_late", "The payment is not late.");

    /// <summary>No sanction regime covers the due date.</summary>
    /// <param name="due">The due.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException RavvedimentoNoRegime(DateOnly due) =>
        new("tax_payments_ravvedimento_no_regime", "No sanction regime covers the due date.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["date"] = due.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });

    /// <summary>No ravvedimento band covers the delay.</summary>
    /// <param name="days">The days.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException RavvedimentoNoTier(int days) =>
        new("tax_payments_ravvedimento_no_tier", "No ravvedimento band covers the delay.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["days"] = days });

    /// <summary>No legal interest rate is defined for the date.</summary>
    /// <param name="day">The day.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException InterestRateMissing(DateOnly day) =>
        new("tax_payments_interest_rate_missing", "No legal interest rate is defined for the date.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["date"] = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });

    /// <summary>The tax code is unknown.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TaxCodeUnknown(string code) =>
        new("tax_payments_tax_code_unknown", "The tax code is unknown.", parameters: new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>The installment plan does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ScheduleNotFound() =>
        new("tax_payments_swiss_schedule_not_found", "The installment plan does not exist.", parameters: null);

    /// <summary>The installment does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException InstallmentNotFound() =>
        new("tax_payments_installment_not_found", "The installment does not exist.", parameters: null);

    /// <summary>No tax rule covers the authority and year.</summary>
    /// <param name="level">The level.</param>
    /// <param name="canton">The canton.</param>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException SwissRuleMissing(string level, string? canton) =>
        new("tax_payments_swiss_rule_missing", "No tax rule covers the authority and year.", parameters: new Dictionary<string, object?>(StringComparer.Ordinal) { ["authority"] = level, ["canton"] = canton });

    /// <summary>The QR-bill is not valid.</summary>
    /// <param name="reason">The reason.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException QrBillInvalid(string reason) =>
        new("tax_payments_qr_bill_invalid", "The QR-bill is not valid.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = reason });

    /// <summary>Complete the taxpayer profile with the name and the debtor IBAN.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException PainNoDebtor() =>
        new("tax_payments_pain001_no_debtor", "Complete the taxpayer profile with the name and the debtor IBAN.");

    /// <summary>The installment has no QR-bill.</summary>
    /// <param name="number">The number.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException PainReferenceMissing(int number) =>
        new("tax_payments_pain001_reference_missing", "The installment has no QR-bill.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number });

    /// <summary>No installment can be paid.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException PainNoInstallments() =>
        new("tax_payments_pain001_no_installments", "No installment can be paid.");

    /// <summary>The installments have different currencies.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException PainMixedCurrencies() =>
        new("tax_payments_pain001_rejected", "The installments have different currencies.");

    /// <summary>The payment order does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PainExportNotFound() =>
        new("tax_payments_pain001_export_not_found", "The payment order does not exist.", parameters: null);
}

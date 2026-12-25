// <copyright file="TaxVstErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>The business errors of the Verrechnungssteuer.</summary>
public static class TaxVstErrors
{
    /// <summary>The declaration does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DeclarationNotFound() =>
        new("tax_payments_vst_declaration_not_found", "The declaration does not exist.", parameters: null);

    /// <summary>The refund claim does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ClaimNotFound() =>
        new("tax_payments_vst_claim_not_found", "The refund claim does not exist.", parameters: null);

    /// <summary>The declaration referenced by a claim does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException UnknownDeclaration() =>
        new("tax_payments_vst_unknown_declaration", "The selected declaration is invalid.");

    /// <summary>The declaration was already filed.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException AlreadyDeclared() =>
        new("tax_payments_vst_already_declared", "The declaration has already been filed.");

    /// <summary>The declaration is not filed yet.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException NotDeclared() =>
        new("tax_payments_vst_not_declared", "File the declaration with the ESTV first.");

    /// <summary>The tax was already paid.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException AlreadyPaid() =>
        new("tax_payments_vst_already_paid", "The tax has already been paid.");

    /// <summary>The payment is below the tax due.</summary>
    /// <param name="due">The tax due.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException PaymentInsufficient(decimal due) =>
        new(
            "tax_payments_vst_payment_insufficient",
            "The payment is below the tax due.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["due"] = due.ToString("0.00", CultureInfo.InvariantCulture) });

    /// <summary>The claim was already filed.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ClaimAlreadyFiled() =>
        new("tax_payments_vst_claim_already_filed", "The refund claim has already been filed.");

    /// <summary>The right to the refund expired.</summary>
    /// <param name="deadline">The expiry.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ClaimExpired(DateOnly deadline) =>
        new(
            "tax_payments_vst_claim_expired",
            "The right to the refund has expired.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["deadline"] = deadline.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });

    /// <summary>The claim is not filed yet.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ClaimNotFiled() =>
        new("tax_payments_vst_claim_not_filed", "File the refund claim first.");

    /// <summary>The refund was already recorded.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ClaimAlreadyRefunded() =>
        new("tax_payments_vst_claim_already_refunded", "The refund has already been recorded.");
}

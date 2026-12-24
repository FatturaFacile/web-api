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
}

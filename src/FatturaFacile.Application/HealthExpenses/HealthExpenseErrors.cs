// <copyright file="HealthExpenseErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>The business errors of the health expenses module. The messages never carry patient data.</summary>
public static class HealthExpenseErrors
{
    /// <summary>The flagged expense does not exist in the tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ExpenseNotFound() =>
        new("tessera_sanitaria_expense_not_found", "The health expense does not exist.", parameters: null);

    /// <summary>The document to flag does not exist in the tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DocumentNotFound() =>
        new("tessera_sanitaria_document_not_found", "The document does not exist.", parameters: null);

    /// <summary>The flow is turned off.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException Disabled() =>
        new("tessera_sanitaria_disabled", "tessera_sanitaria", "Tessera Sanitaria is not enabled for this company.");

    /// <summary>The document is already flagged.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException AlreadyFlagged() =>
        new("tessera_sanitaria_already_flagged", "This document is already flagged as a health expense.");

    /// <summary>The payment is dated before the document and is not an advance.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PaymentBeforeIssue() =>
        new("tessera_sanitaria_payment_before_issue", "payment_date", "The payment date is before the issue date: mark it as an advance payment.");
}

// <copyright file="InvoiceLifecycleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The rules that guard the change and the deletion of an invoice (Laravel "InvoicePolicy" and
/// "InvoiceController::update"). The sending states of the electronic invoice, which also lock an invoice in Laravel, belong
/// to the SDI slice.
/// </summary>
public static class InvoiceLifecycleRules
{
    /// <summary>
    /// Refuses to change an invoice that was paid in full (403).
    /// </summary>
    /// <param name="document">The invoice.</param>
    /// <exception cref="ForbiddenAccessException">The invoice is paid.</exception>
    public static void AssertUpdatable(Invoice document)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (string.Equals(document.PaymentStatus, InvoiceStatuses.Paid, StringComparison.Ordinal))
        {
            throw new ForbiddenAccessException("A paid invoice cannot be changed.");
        }
    }

    /// <summary>
    /// Refuses to delete an issued invoice or one with collected payments (403): issued documents are corrected with credit
    /// notes.
    /// </summary>
    /// <param name="document">The invoice.</param>
    /// <exception cref="ForbiddenAccessException">The invoice is posted or has payments.</exception>
    public static void AssertDeletable(Invoice document)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (string.Equals(document.Status, InvoiceStatuses.Posted, StringComparison.Ordinal))
        {
            throw new ForbiddenAccessException("An issued invoice cannot be deleted: correct it with a credit note.");
        }

        if (!string.Equals(document.PaymentStatus, InvoiceStatuses.Unpaid, StringComparison.Ordinal) || document.TotalPaid > 0m)
        {
            throw new ForbiddenAccessException("An invoice with payments cannot be deleted.");
        }
    }

    /// <summary>
    /// Refuses a new due date of an issued invoice (it is part of its payment schedule) and one before the document date.
    /// </summary>
    /// <param name="document">The invoice.</param>
    /// <param name="dueDate">The new due date, or <see langword="null"/> to clear it.</param>
    /// <exception cref="RequestValidationException">The invoice is issued, or the date is before the document date (error on "due_date").</exception>
    public static void AssertDueDateChangeable(Invoice document, DateOnly? dueDate)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (string.Equals(document.Status, InvoiceStatuses.Posted, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField("due_date", "The due date of an issued invoice cannot be changed.");
        }

        if (dueDate is { } due && document.Date > due)
        {
            throw RequestValidationException.ForField("due_date", $"The due date field must be a date after or equal to {document.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}.");
        }
    }
}

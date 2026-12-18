// <copyright file="ExpenseErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>The failures of expense reports.</summary>
public static class ExpenseErrors
{
    /// <summary>Expense report not found.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException ReportNotFound() => new("prj_expense_report_not_found", "Expense report not found.", parameters: null);

    /// <summary>Expense line not found.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException ItemNotFound() => new("prj_expense_item_not_found", "Expense line not found.", parameters: null);

    /// <summary>The line has no receipt.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException ReceiptNotFound() => new("prj_expense_receipt_not_found", "The line has no receipt.", parameters: null);

    /// <summary>Only draft or rejected reports can be changed.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException Locked(string status) =>
        new("prj_expense_locked", "Only draft or rejected expense reports can be changed.", Current(status));

    /// <summary>Only submitted reports can be approved.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException ApproveOnlySubmitted(string status) =>
        new("prj_expense_approve_only_submitted", "Only submitted expense reports can be approved.", Current(status));

    /// <summary>Only submitted reports can be rejected.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException RejectOnlySubmitted(string status) =>
        new("prj_expense_reject_only_submitted", "Only submitted expense reports can be rejected.", Current(status));

    /// <summary>Only approved reports can be marked as paid.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException PaidOnlyApproved(string status) =>
        new("prj_expense_paid_only_approved", "Only approved expense reports can be marked as paid.", Current(status));

    /// <summary>Only drafts can be deleted.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException DeleteOnlyDraft(string status) =>
        new("prj_expense_delete_only_draft", "Only draft expense reports can be deleted.", Current(status));

    /// <summary>Expense lines are recorded on the project.</summary>
    /// <returns>The failure.</returns>
    public static ConflictException ProjectHasExpenses() => new("prj_project_has_expenses", "Expense lines are recorded on the project.");

    /// <summary>The report has no lines.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException NoItems() => new("prj_expense_no_items", "items", "The expense report has no lines.");

    /// <summary>The amount of a line is not positive.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException AmountPositive(string field) => new("prj_expense_amount_positive", field, "The amount of the line must be positive.");

    /// <summary>There is no exchange rate to the currency of the company.</summary>
    /// <param name="currency">The currency of the report.</param>
    /// <param name="date">The day of the expense.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException FxRateMissing(string currency, DateOnly date)
    {
        var day = date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        return new(
            "prj_expense_fx_rate_missing",
            "currency",
            $"No exchange rate from {currency} to the currency of the company is known for {day}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["currency"] = currency, ["date"] = day });
    }

    private static Dictionary<string, object?> Current(string state) => new(StringComparer.Ordinal) { ["status"] = state };
}

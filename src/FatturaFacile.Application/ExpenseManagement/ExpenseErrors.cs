// <copyright file="ExpenseErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The business errors of the expense management module.</summary>
public static class ExpenseErrors
{
    /// <summary>The caller may not do this in expense management.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException Forbidden() =>
        new("expense_forbidden", "You are not allowed to do this in expense management.");

    /// <summary>The card does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException CardAccountNotFound() => new("expense_card_account_not_found", "Card account not found.", parameters: null);

    /// <summary>The card statement line does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException CardTransactionNotFound() => new("expense_card_transaction_not_found", "Card transaction not found.", parameters: null);

    /// <summary>The expense line does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException LineNotFound() => new("expense_line_not_found", "Expense line not found.", parameters: null);

    /// <summary>The expense category does not exist or is not offered.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException CategoryNotFound() => new(
        "expense_category_not_found",
        "category_id",
        "Expense category not found.");

    /// <summary>The statement line does not match the expense line (currency or data) or nothing is matched.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException CardTransactionMismatch() => new(
        "expense_card_transaction_mismatch",
        "matches",
        "The card transaction does not match the expense line (currency or data).");

    /// <summary>The statement line or the expense line is already matched.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException CardTransactionAlreadyMatched() => new(
        "expense_card_transaction_already_matched",
        "matches",
        "The card transaction or the expense line is already matched.");

    /// <summary>The matched amounts exceed the statement line.</summary>
    /// <param name="amount">The amount of the statement line.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException AmountExceedsTransaction(string amount) => new(
        "expense_amount_exceeds_transaction",
        "matches",
        $"The matched amounts exceed the card transaction ({amount}).",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["amount"] = amount });

    /// <summary>The statement line is in a status that does not allow the action.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The wanted status.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException InvalidTransition(string from, string to) => new(
        "expense_invalid_transition",
        $"The card transaction cannot move from {from} to {to}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to });

    /// <summary>The lines of the report can no longer be changed.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ReportNotEditable() => new(
        "expense_report_not_editable",
        "The expense report can no longer be edited.");

    /// <summary>The tables have no cost per kilometre for the vehicle on that date.</summary>
    /// <param name="vehicle">The vehicle code.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException VehicleRateNotFound(string vehicle) => new(
        "expense_vehicle_rate_not_found",
        "vehicle_class_code",
        $"No cost-per-km rate found for vehicle {vehicle} on that date.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["vehicle"] = vehicle });

    /// <summary>Creates the error of an expense report that does not exist or belongs to another company.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ReportNotFound() => new("expense_report_not_found", "Expense report not found.", parameters: null);

    /// <summary>Creates the error of a receipt that does not exist or whose file is gone.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ReceiptNotFound() => new("expense_receipt_not_found", "Receipt not found.", parameters: null);

    /// <summary>Creates the error of an employee that does not belong to the company.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException EmployeeNotFound() => new(
        "expense_employee_not_found",
        "employee_id",
        "The employee does not belong to the company.");

    /// <summary>Creates the error of a report that cannot take the requested status.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The requested status.</param>
    /// <returns>The error.</returns>
    public static ConflictException ReportInvalidTransition(string from, string to) => new(
        "expense_report_invalid_transition",
        $"The expense report cannot move from {from} to {to}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to });

    /// <summary>Creates the error of an approved amount above the total of the report.</summary>
    /// <param name="total">The total of the report.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ApprovedAmountExceedsTotal(string total) => new(
        "expense_approved_amount_exceeds_total",
        "approved_amount",
        $"The approved amount cannot exceed the total of the report ({total}).",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["total"] = total });

    /// <summary>Creates the error of a report with nothing to pay.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NothingToPay() => new(
        "expense_payout_nothing_to_pay",
        "channel",
        "The expense report has no approved amount to pay.");

    /// <summary>Creates the error of a period that ends before it starts.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PeriodReversed() => new(
        "expense_period_reversed",
        "period_end",
        "The period end field must be a date after or equal to period start.");
}

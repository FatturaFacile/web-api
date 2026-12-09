// <copyright file="StatementErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// The problems of the commission statements. The codes are the "agent_commissions.errors" keys of the Laravel module; a wrong
/// status is a conflict (409), every other refusal an unprocessable request (422).
/// </summary>
public static class StatementErrors
{
    /// <summary>The statement does not exist.</summary>
    public const string NotFound = "agent_commissions_statement_not_found";

    /// <summary>The agent of a statement does not exist.</summary>
    public const string AgentInvalid = "agent_commissions_statement_agent_invalid";

    /// <summary>No commission is due in the period.</summary>
    public const string NothingToSettle = "nothing_to_settle";

    /// <summary>The end of the period is before its start.</summary>
    public const string InvalidPeriod = "invalid_period";

    /// <summary>The period spans two calendar years.</summary>
    public const string PeriodSpansYears = "period_spans_years";

    /// <summary>The period overlaps a statement already drawn for the agent.</summary>
    public const string PeriodOverlap = "period_overlap";

    /// <summary>The collection of an invoice of the statement is no longer reconciled.</summary>
    public const string PayoutBlocked = "payout_blocked";

    /// <summary>Only a draft statement is approved.</summary>
    public const string OnlyDraftCanBeApproved = "only_draft_can_be_approved";

    /// <summary>Only a draft or approved statement is voided.</summary>
    public const string CannotVoid = "cannot_void";

    /// <summary>The commission invoice is prepared only for an approved statement.</summary>
    public const string OnlyApprovedCanBeInvoiced = "only_approved_can_be_invoiced";

    /// <summary>Only an approved or invoiced statement is paid.</summary>
    public const string OnlyApprovedCanBePaid = "only_approved_can_be_paid";

    /// <summary>The agent is paid on salary, so there is no invoice to prepare.</summary>
    public const string SettledOnSalary = "settled_on_salary";

    /// <summary>The agent has no e-mail address to send the statement to.</summary>
    public const string NoRecipient = "no_recipient";

    /// <summary>Gets the problem of an unknown statement.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Statement() => new(NotFound, "Statement not found.", parameters: null);

    /// <summary>Gets the refusal of a statement that is in the wrong status for an action.</summary>
    /// <param name="code">The code of the action.</param>
    /// <returns>The exception.</returns>
    public static ConflictException WrongStatus(string code) => new(code, "The statement is in the wrong status for this action.");

    /// <summary>Gets the refusal of a period in which nothing is due.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Nothing() => new(NothingToSettle, "No commission is due in this period.");

    /// <summary>Gets the refusal of a period that ends before it starts.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException EndBeforeStart() => new(InvalidPeriod, "The end of the period is before its start.");

    /// <summary>Gets the refusal of a period that spans two calendar years.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException SpansYears() =>
        new(PeriodSpansYears, "A statement cannot span two calendar years: the Enasarco ceiling is yearly.");

    /// <summary>Gets the refusal of a period that overlaps a statement already drawn.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Overlap() => new(PeriodOverlap, "The period overlaps a statement already drawn for this agent.");

    /// <summary>Gets the refusal of a payout that waits for a reconciled collection.</summary>
    /// <param name="invoices">The numbers of the invoices.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Blocked(string invoices) =>
        new(
            PayoutBlocked,
            "Payout blocked: the collection of these invoices is no longer reconciled: " + invoices,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["invoices"] = invoices });

    /// <summary>Gets the refusal of an invoice for an agent paid on salary.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException OnSalary() =>
        new(SettledOnSalary, "This agent is settled on salary: there is no invoice to prepare.");

    /// <summary>Gets the refusal of a statement without a recipient.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException MissingRecipient() => new(NoRecipient, "The agent has no email address.");

    /// <summary>Gets the text of a year as the numbering uses it.</summary>
    /// <param name="year">The year.</param>
    /// <returns>The text.</returns>
    public static string YearText(int year) => year.ToString(CultureInfo.InvariantCulture);
}

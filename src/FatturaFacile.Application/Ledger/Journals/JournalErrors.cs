// <copyright file="JournalErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The errors of the journal (Laravel "LedgerConflictException", "LedgerPostingException", "FiscalPeriodException" and the
/// "general_ledger_errors.journal" messages). The codes of the 404, 409 and 403 answers are keys under "problems" in the translations;
/// the placeholders are ":status", ":name", ":date" and ":code". The 422 answers keep the English messages under the "ledger" and
/// "fiscal_period" fields, like Laravel.
/// </summary>
public static class JournalErrors
{
    /// <summary>
    /// The code of a journal that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string JournalNotFound = "ledger_journal_not_found";

    /// <summary>
    /// The code of a recurring journal that does not exist.
    /// </summary>
    public const string RecurringNotFound = "ledger_recurring_journal_not_found";

    /// <summary>
    /// The code of a journal that cannot be submitted because it is not a draft.
    /// </summary>
    public const string SubmitOnlyDraft = "ledger_journal_submit_only_draft";

    /// <summary>
    /// The code of a journal that cannot be approved because it does not wait for approval.
    /// </summary>
    public const string ApproveOnlyPending = "ledger_journal_approve_only_pending";

    /// <summary>
    /// The code of a journal that cannot be rejected because it does not wait for approval.
    /// </summary>
    public const string RejectOnlyPending = "ledger_journal_reject_only_pending";

    /// <summary>
    /// The code of a journal that needs a second person before it is posted.
    /// </summary>
    public const string NeedsSecondApproval = "ledger_journal_needs_second_approval";

    /// <summary>
    /// The code of an approval by the person who wrote or submitted the journal.
    /// </summary>
    public const string FourEyes = "ledger_journal_four_eyes";

    /// <summary>
    /// The code of a journal in a status that cannot be posted.
    /// </summary>
    public const string PostStatus = "ledger_journal_post_status";

    /// <summary>
    /// The code of a reversal of a journal that is not posted.
    /// </summary>
    public const string ReverseStatus = "ledger_journal_reverse_status";

    /// <summary>
    /// The code of a reversal of the entry of a posted VAT settlement.
    /// </summary>
    public const string VatSettlementLocked = "ledger_journal_vat_settlement_locked";

    /// <summary>
    /// The code of a recurring journal that ended.
    /// </summary>
    public const string RecurringEnded = "ledger_recurring_journal_ended";

    /// <summary>
    /// The code of a recurring journal that is not active.
    /// </summary>
    public const string RecurringNotActive = "ledger_recurring_journal_not_active";

    /// <summary>
    /// The code of a recurring journal that is not due yet.
    /// </summary>
    public const string RecurringNotDue = "ledger_recurring_journal_not_due";

    /// <summary>
    /// The validation field of the posting errors.
    /// </summary>
    public const string LedgerField = "ledger";

    /// <summary>
    /// The validation field of the fiscal period errors.
    /// </summary>
    public const string PeriodField = "fiscal_period";

    /// <summary>
    /// Builds the error of a journal that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException JournalMissing() =>
        new(JournalNotFound, "The journal does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a recurring journal that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException RecurringMissing() =>
        new(RecurringNotFound, "The recurring journal does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a journal that is submitted although it is not a draft.
    /// </summary>
    /// <param name="status">The status of the journal.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException NotDraftForSubmit(string status) =>
        new(SubmitOnlyDraft, $"Only a draft can be submitted for approval; this journal is [{status}].", Status(status));

    /// <summary>
    /// Builds the error of a journal that is approved although it does not wait for approval.
    /// </summary>
    /// <param name="status">The status of the journal.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException NotPendingForApprove(string status) =>
        new(ApproveOnlyPending, $"Only a journal waiting for approval can be approved; this journal is [{status}].", Status(status));

    /// <summary>
    /// Builds the error of a journal that is rejected although it does not wait for approval.
    /// </summary>
    /// <param name="status">The status of the journal.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException NotPendingForReject(string status) =>
        new(RejectOnlyPending, $"Only a journal waiting for approval can be rejected; this journal is [{status}].", Status(status));

    /// <summary>
    /// Builds the error of a journal that is posted directly although it needs a second person.
    /// </summary>
    /// <returns>The error (409).</returns>
    public static ConflictException NeedsApproval() =>
        new(NeedsSecondApproval, "This journal needs the approval of a second person: submit it and have it approved.");

    /// <summary>
    /// Builds the error of an approval by the author or the submitter of the journal.
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException SamePerson() =>
        new(FourEyes, "Four-eyes principle: the journal must be approved by a person other than the one who wrote or submitted it.");

    /// <summary>
    /// Builds the error of a journal that cannot be posted in its status.
    /// </summary>
    /// <param name="status">The status of the journal.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException CannotPost(string status) =>
        new(PostStatus, $"Journal entry in status [{status}] cannot be posted: only drafts and entries waiting for approval can.", Status(status));

    /// <summary>
    /// Builds the error of a reversal of a journal that is not posted.
    /// </summary>
    /// <returns>The error (409).</returns>
    public static ConflictException OnlyPostedReversible() =>
        new(ReverseStatus, "Only posted journal entries can be reversed.");

    /// <summary>
    /// Builds the error of a reversal of the entry of a posted VAT settlement.
    /// </summary>
    /// <returns>The error (409).</returns>
    public static ConflictException VatSettlementNotReversible() =>
        new(VatSettlementLocked, "The entry of a posted VAT settlement cannot be reversed: correct the next period.");

    /// <summary>
    /// Builds the error of a status change of a recurring journal that ended.
    /// </summary>
    /// <returns>The error (409).</returns>
    public static ConflictException RecurringHasEnded() =>
        new(RecurringEnded, "An ended recurring journal cannot change status.");

    /// <summary>
    /// Builds the error of a run of a recurring journal that is not active.
    /// </summary>
    /// <param name="name">The name of the template.</param>
    /// <param name="status">The status of the template.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException RecurringIsNotActive(string name, string status) =>
        new(
            RecurringNotActive,
            $"Recurring journal [{name}] is {status}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = name, ["status"] = status });

    /// <summary>
    /// Builds the error of a run of a recurring journal that is not due yet.
    /// </summary>
    /// <param name="name">The name of the template.</param>
    /// <param name="date">The next due date.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException RecurringIsNotDue(string name, DateOnly date)
    {
        var text = LedgerDateFormat.Day(date);
        return new ConflictException(
            RecurringNotDue,
            $"Recurring journal [{name}] is next due on {text}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = name, ["date"] = text });
    }

    /// <summary>
    /// Builds a posting error (Laravel "LedgerPostingException": 422, field "ledger").
    /// </summary>
    /// <param name="message">The English message.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException Posting(string message) =>
        RequestValidationException.ForField(LedgerField, message);

    /// <summary>
    /// Builds a fiscal period error (Laravel "FiscalPeriodException": 422, field "fiscal_period").
    /// </summary>
    /// <param name="message">The English message.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException Period(string message) =>
        RequestValidationException.ForField(PeriodField, message);

    /// <summary>
    /// Builds the error of lines that do not balance or carry a negative amount.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException Unbalanced() =>
        Posting("Journal entry lines must balance with positive debit/credit values.");

    /// <summary>
    /// Builds the error of a date that no fiscal period contains.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException NoPeriodForDate(DateOnly date) =>
        Period($"No fiscal period contains the date {LedgerDateFormat.Day(date)}: open the fiscal year before posting to it.");

    /// <summary>
    /// Builds the error of a date whose fiscal period is closed.
    /// </summary>
    /// <param name="periodName">The name of the period.</param>
    /// <param name="date">The date.</param>
    /// <returns>The error (409).</returns>
    public static PeriodLockedException PeriodClosed(string periodName, DateOnly date) =>
        new(PeriodField, $"Fiscal period [{periodName}] containing the date {LedgerDateFormat.Day(date)} is closed: the document cannot be posted to it.");

    /// <summary>
    /// Builds the error of a posting date outside the fiscal period.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="periodName">The name of the period.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException DateOutsidePeriod(DateOnly date, string periodName) =>
        Period($"Posting date {LedgerDateFormat.Day(date)} is outside fiscal period [{periodName}].");

    /// <summary>
    /// Builds the error of a period locked for the postings of the general ledger.
    /// </summary>
    /// <param name="periodName">The name of the period.</param>
    /// <returns>The error (409).</returns>
    public static PeriodLockedException PeriodLocked(string periodName) =>
        new(LedgerField, $"Fiscal period [{periodName}] is locked for General Ledger postings.");

    /// <summary>
    /// Builds the error of a draft whose period is locked.
    /// </summary>
    /// <param name="periodName">The name of the period.</param>
    /// <returns>The error (409).</returns>
    public static PeriodLockedException DraftPeriodLocked(string periodName) =>
        new(LedgerField, $"Fiscal period [{periodName}] is locked for postings.");

    /// <summary>
    /// Builds the error of a reversal whose target period is locked.
    /// </summary>
    /// <param name="periodName">The name of the period.</param>
    /// <returns>The error (409).</returns>
    public static PeriodLockedException TargetPeriodLocked(string periodName) =>
        new(LedgerField, $"Target fiscal period [{periodName}] is locked for reversals.");

    /// <summary>
    /// Builds the error of a draft whose lines do not balance.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException UnbalancedDraft() =>
        Posting("Journal entry lines must balance before posting.");

    /// <summary>
    /// Builds the error of a conversion into the accounting currency that leaves a residual no rounding line may absorb.
    /// </summary>
    /// <param name="currency">The accounting currency.</param>
    /// <param name="difference">The difference of the sides.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException ConversionResidual(string currency, decimal difference) =>
        Posting($"Journal entry lines must balance in the accounting currency {currency}: they differ by {JournalAmounts.Text(difference)}.");

    /// <summary>
    /// Builds the error of an account that is not in the chart of the tenant.
    /// </summary>
    /// <param name="accountId">The account.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException ForeignAccount(Guid accountId) =>
        Posting($"Ledger account [{accountId.ToString("D", CultureInfo.InvariantCulture)}] does not belong to the chart of accounts of this tenant.");

    /// <summary>
    /// Builds the error of a role without default posting account.
    /// </summary>
    /// <param name="role">The role.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException MissingPostingAccount(string role) =>
        Posting($"No default posting account is set for [{role}]: choose one with PUT /api/v1/general-ledger/settings.");

    private static Dictionary<string, object?> Status(string value) =>
        new(StringComparer.Ordinal) { ["status"] = value };
}

// <copyright file="JournalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// A journal as the API returns it (Laravel "JournalEntryResource"). The count of open notes of the fiduciary portal is only given by
/// the list, and is always 0 because the portal is not ported.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="FiscalPeriodId">The fiscal period.</param>
/// <param name="BatchId">The batch.</param>
/// <param name="EntryNumber">The entry number.</param>
/// <param name="JournalNumber">The progressive libro giornale number.</param>
/// <param name="FiscalYearId">The fiscal year.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="DocumentDate">The document date.</param>
/// <param name="LedgerType">The book.</param>
/// <param name="JournalType">The journal type.</param>
/// <param name="Description">The description.</param>
/// <param name="SourceDocumentType">The type of the source document.</param>
/// <param name="SourceDocumentId">The source document.</param>
/// <param name="Status">The status.</param>
/// <param name="TotalAmount">The total with four decimals.</param>
/// <param name="PostedAt">The instant of the posting.</param>
/// <param name="ReversedAt">The instant of the reversal.</param>
/// <param name="ReversalJournalEntryId">The reversal, or the reversed journal.</param>
/// <param name="AutoReverseOn">The date of the automatic reversal.</param>
/// <param name="CreatedBy">The author.</param>
/// <param name="SubmittedBy">The user who sent the journal to approval.</param>
/// <param name="SubmittedAt">The instant of the submission.</param>
/// <param name="ApprovedBy">The approver.</param>
/// <param name="ApprovedAt">The instant of the approval.</param>
/// <param name="RejectedBy">The user who rejected the journal.</param>
/// <param name="RejectedAt">The instant of the rejection.</param>
/// <param name="RejectionReason">The reason of the rejection.</param>
/// <param name="RecurringJournalId">The recurring journal that posted this journal.</param>
/// <param name="FiduciaryVerified">Whether the fiduciary verified the journal.</param>
/// <param name="FiduciaryVerifiedAt">The instant of the verification.</param>
/// <param name="FiduciaryVerifiedBy">The fiduciary who verified the journal.</param>
/// <param name="FiduciaryVerificationNote">The note of the verification.</param>
/// <param name="OpenNotesCount">The number of open fiduciary notes, only in the list.</param>
/// <param name="Lines">The lines.</param>
public sealed record JournalDto(
    Guid Id,
    Guid? TenantId,
    Guid FiscalPeriodId,
    Guid? BatchId,
    string EntryNumber,
    int? JournalNumber,
    Guid? FiscalYearId,
    string PostingDate,
    string DocumentDate,
    string LedgerType,
    string JournalType,
    string Description,
    string? SourceDocumentType,
    Guid? SourceDocumentId,
    string Status,
    string TotalAmount,
    string? PostedAt,
    string? ReversedAt,
    Guid? ReversalJournalEntryId,
    string? AutoReverseOn,
    Guid? CreatedBy,
    Guid? SubmittedBy,
    string? SubmittedAt,
    Guid? ApprovedBy,
    string? ApprovedAt,
    Guid? RejectedBy,
    string? RejectedAt,
    string? RejectionReason,
    Guid? RecurringJournalId,
    bool FiduciaryVerified,
    string? FiduciaryVerifiedAt,
    Guid? FiduciaryVerifiedBy,
    string? FiduciaryVerificationNote,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? OpenNotesCount,
    IReadOnlyList<JournalLineDto> Lines)
{
    /// <summary>
    /// Builds the DTO of a journal.
    /// </summary>
    /// <param name="entry">The journal.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="openNotesCount">The number of open notes, or <see langword="null"/> to leave the field out.</param>
    /// <returns>The DTO.</returns>
    public static JournalDto From(JournalEntry entry, IReadOnlyList<JournalLine> lines, int? openNotesCount = null)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(lines);
        return new JournalDto(
            entry.Id,
            entry.TenantId,
            entry.FiscalPeriodId,
            entry.BatchId,
            entry.EntryNumber,
            entry.JournalNumber,
            entry.FiscalYearId,
            LedgerDateFormat.Day(entry.PostingDate),
            LedgerDateFormat.Day(entry.DocumentDate),
            entry.LedgerType,
            entry.JournalType,
            entry.Description,
            entry.SourceDocumentType,
            entry.SourceDocumentId,
            entry.Status,
            JournalAmounts.Text(entry.TotalAmount),
            LedgerDateFormat.Instant(entry.PostedAt),
            LedgerDateFormat.Instant(entry.ReversedAt),
            entry.ReversalJournalEntryId,
            entry.AutoReverseOn is { } reverse ? LedgerDateFormat.Day(reverse) : null,
            entry.CreatedBy,
            entry.SubmittedBy,
            LedgerDateFormat.Instant(entry.SubmittedAt),
            entry.ApprovedBy,
            LedgerDateFormat.Instant(entry.ApprovedAt),
            entry.RejectedBy,
            LedgerDateFormat.Instant(entry.RejectedAt),
            entry.RejectionReason,
            entry.RecurringJournalId,
            entry.FiduciaryVerified,
            LedgerDateFormat.Instant(entry.FiduciaryVerifiedAt),
            entry.FiduciaryVerifiedBy,
            entry.FiduciaryVerificationNote,
            openNotesCount,
            [.. lines.OrderBy(l => l.LineNumber).Select(JournalLineDto.From)]);
    }

    /// <summary>
    /// Builds the DTO of a posted journal.
    /// </summary>
    /// <param name="posted">The journal with its lines.</param>
    /// <returns>The DTO.</returns>
    public static JournalDto From(PostedJournal posted)
    {
        ArgumentNullException.ThrowIfNull(posted);
        return From(posted.Entry, posted.Lines);
    }
}

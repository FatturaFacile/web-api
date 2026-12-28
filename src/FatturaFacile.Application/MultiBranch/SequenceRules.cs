// <copyright file="SequenceRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The rules of a sectional sequence in the Italian and in the Swiss jurisdiction.</summary>
public static class SequenceRules
{
    private static readonly string[] SdiTypes = [SequenceDocumentTypes.SalesInvoice, SequenceDocumentTypes.CreditNote, SequenceDocumentTypes.InternalTransferInvoice];

    /// <summary>Gets the first broken rule of a sequence, when any.</summary>
    /// <param name="swiss">Whether the company is Swiss.</param>
    /// <param name="sequence">The sequence.</param>
    /// <param name="branch">The branch of the sequence.</param>
    /// <param name="activity">The separate activity of the sequence, when any.</param>
    /// <param name="takenSeries">The SDI series of the other sequences of the same type and year.</param>
    /// <returns>The issue, or <see langword="null"/> when the sequence complies.</returns>
    public static BranchIssue? Validate(bool swiss, SectionalDocumentSequence sequence, Branch branch, SeparateVatActivityArt36? activity, IReadOnlyCollection<string> takenSeries)
    {
        ArgumentNullException.ThrowIfNull(sequence);
        ArgumentNullException.ThrowIfNull(branch);
        ArgumentNullException.ThrowIfNull(takenSeries);
        return swiss ? Swiss(sequence, activity) : SeparateActivity(sequence, branch, activity) ?? Series(sequence, takenSeries);
    }

    /// <summary>Gets the FatturaPA document type of a document type.</summary>
    /// <param name="documentType">The document type.</param>
    /// <returns>"TD01", "TD04", "TD27" or <see langword="null"/>.</returns>
    public static string? DocumentTypeCode(string documentType) => documentType switch
    {
        SequenceDocumentTypes.SalesInvoice => "TD01",
        SequenceDocumentTypes.CreditNote => "TD04",
        SequenceDocumentTypes.InternalTransferInvoice => "TD27",
        _ => null,
    };

    private static BranchIssue? Swiss(SectionalDocumentSequence sequence, SeparateVatActivityArt36? activity)
    {
        var internalTransfer = string.Equals(sequence.DocumentType, SequenceDocumentTypes.InternalTransferInvoice, StringComparison.Ordinal)
            ? new BranchIssue("document_type", "internal_transfer_not_applicable_ch", "Internal transfer invoices under Art. 36 do not exist for Swiss companies.")
            : null;
        return activity is null
            ? internalTransfer
            : new BranchIssue("separate_vat_activity_art36_id", "art36_not_applicable_ch", "Separate activities under Art. 36 DPR 633/72 apply to Italian companies only.");
    }

    private static BranchIssue? SeparateActivity(SectionalDocumentSequence sequence, Branch branch, SeparateVatActivityArt36? activity)
    {
        var internalTransfer = string.Equals(sequence.DocumentType, SequenceDocumentTypes.InternalTransferInvoice, StringComparison.Ordinal);
        var own = sequence.SeparateVatActivityArt36Id;

        // Art. 36: the registers of a separate activity are kept apart, so the sequences of a branch tied to an activity belong to that activity.
        var tied = !internalTransfer && branch.SeparateVatActivityArt36Id is not null;
        var (code, message) = (own is null, internalTransfer || tied, tied && own != branch.SeparateVatActivityArt36Id, activity is { IsActive: false }) switch
        {
            (true, true, _, _) => ("art36_activity_required", "The sequence requires the separate activity of Art. 36 DPR 633/72."),
            (_, _, true, _) => ("art36_activity_branch_mismatch", "The separate activity of the sequence must be the one of the branch."),
            (_, _, _, true) => ("art36_activity_inactive", "The separate activity is not active."),
            _ => (null, string.Empty),
        };
        return code is null ? null : new BranchIssue("separate_vat_activity_art36_id", code, message);
    }

    private static BranchIssue? Series(SectionalDocumentSequence sequence, IReadOnlyCollection<string> takenSeries)
    {
        if (!SdiTypes.Contains(sequence.DocumentType, StringComparer.Ordinal))
        {
            return null;
        }

        var series = sequence.SdiSeriesCode ?? string.Empty;
        var (code, message) = series switch
        {
            "" => ("sdi_series_required", "The SDI series is required for this document type."),
            _ when series.Length > 20 || !series.All(static c => char.IsAsciiLetterOrDigit(c) || c is '/' or '-') =>
                ("sdi_series_invalid", "The SDI series may only contain letters, digits, '/' and '-' (20 characters at most)."),
            _ when takenSeries.Contains(series, StringComparer.OrdinalIgnoreCase) =>
                ("sdi_series_duplicate", "The SDI series is already used by another sequence of the same type and year."),
            _ => (null, string.Empty),
        };
        return code is null ? null : new BranchIssue("sdi_series_code", code, message);
    }
}

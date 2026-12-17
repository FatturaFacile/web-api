// <copyright file="NonconformityCloser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Closes a non-conformity: every action settled, and serious ones solved by a verified corrective action.</summary>
/// <param name="book">The book.</param>
/// <param name="records">The non-conformities.</param>
/// <param name="findings">The audit findings.</param>
public sealed class NonconformityCloser(NonconformityBook book, IRepository<QualityNonconformity> records, IRepository<QualityAuditFinding> findings)
{
    /// <summary>Closes a non-conformity; the caller saves.</summary>
    /// <param name="record">The open non-conformity.</param>
    /// <param name="notes">The closure notes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">It cannot be closed yet.</exception>
    public Task CloseAsync(QualityNonconformity record, string? notes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return CloseCoreAsync(record, notes, cancellationToken);
    }

    private static void EnsureSeriousIsSolved(QualityNonconformity record, IReadOnlyList<QualityCapaAction> actions)
    {
        if (record.Severity is not (QualityVocabulary.Major or QualityVocabulary.Critical))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(record.RootCause))
        {
            throw QualityErrors.RootCauseRequired();
        }

        if (!actions.Any(a => string.Equals(a.Status, QualityVocabulary.Verified, StringComparison.Ordinal)
            && string.Equals(a.Type, QualityVocabulary.Corrective, StringComparison.Ordinal)))
        {
            throw QualityErrors.VerifiedActionRequired();
        }
    }

    private async Task CloseCoreAsync(QualityNonconformity record, string? notes, CancellationToken cancellationToken)
    {
        var actions = await book.ActionsAsync(record.Id, cancellationToken).ConfigureAwait(false);
        var unsettled = actions.Where(a => !QualityVocabulary.SettledActionStatuses.Contains(a.Status, StringComparer.Ordinal)).Select(a => a.Number).ToList();
        if (unsettled.Count > 0)
        {
            throw QualityErrors.ActionsUnsettled(string.Join(", ", unsettled));
        }

        EnsureSeriousIsSolved(record, actions);

        var from = record.Status;
        record.Status = QualityVocabulary.Closed;
        record.ClosedAt = book.UtcNow;
        record.ClosedBy = book.UserId;
        record.ClosureNotes = notes;
        records.Update(record);
        foreach (var finding in await findings.ListAsync(f => f.NonconformityId == record.Id, cancellationToken).ConfigureAwait(false))
        {
            finding.Status = QualityVocabulary.Closed;
            findings.Update(finding);
        }

        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["capa_actions"] = actions.Count };
        await book.Journal.LogAsync(record, "closed", details, from, record.Status, cancellationToken).ConfigureAwait(false);
        await book.Journal.AuditAsync("QMS_NONCONFORMITY_CLOSED", record, details, cancellationToken).ConfigureAwait(false);
    }
}

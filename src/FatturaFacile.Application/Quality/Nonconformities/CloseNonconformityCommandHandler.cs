// <copyright file="CloseNonconformityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Closes a non-conformity: every action verified or cancelled; a major or critical one also needs a root cause and a verified corrective action.</summary>
/// <param name="book">The non-conformities.</param>
/// <param name="records">The non-conformity records.</param>
/// <param name="findings">The audit findings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseNonconformityCommandHandler(NonconformityBook book, IRepository<QualityNonconformity> records, IRepository<QualityAuditFinding> findings, IUnitOfWork unitOfWork) : IRequestHandler<CloseNonconformityCommand, NonconformityDto>
{
    /// <inheritdoc/>
    public Task<NonconformityDto> Handle(CloseNonconformityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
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

    private async Task<NonconformityDto> HandleCoreAsync(CloseNonconformityCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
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
        record.ClosureNotes = request.ClosureNotes.Value;
        records.Update(record);
        foreach (var finding in await findings.ListAsync(f => f.NonconformityId == record.Id, cancellationToken).ConfigureAwait(false))
        {
            finding.Status = QualityVocabulary.Closed;
            findings.Update(finding);
        }

        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["capa_actions"] = actions.Count };
        await book.Journal.LogAsync(record, "closed", details, from, record.Status, cancellationToken).ConfigureAwait(false);
        await book.Journal.AuditAsync("QMS_NONCONFORMITY_CLOSED", record, details, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(record, cancellationToken).ConfigureAwait(false);
    }
}

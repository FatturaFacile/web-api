// <copyright file="DeleteEvidenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Handles <see cref="DeleteEvidenceCommand"/>.</summary>
/// <param name="vault">The evidence.</param>
/// <param name="records">The evidence repository.</param>
/// <param name="nonconformities">The non-conformities.</param>
/// <param name="journal">The history and the audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteEvidenceCommandHandler(EvidenceVault vault, IRepository<QualityEvidence> records, IRepository<QualityNonconformity> nonconformities, NonconformityJournal journal, IUnitOfWork unitOfWork) : IRequestHandler<DeleteEvidenceCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteEvidenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteEvidenceCommand request, CancellationToken cancellationToken)
    {

        var evidence = await vault.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        records.Remove(evidence);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["kind"] = evidence.Kind };
        await journal.AuditAsync("QMS_EVIDENCE_REMOVED", nameof(QualityEvidence), evidence.Id, details, cancellationToken).ConfigureAwait(false);
        if (evidence.NonconformityId is { } id && await nonconformities.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } record)
        {
            var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["evidence_id"] = evidence.Id };
            await journal.LogAsync(record, "evidence_removed", payload, from: null, to: null, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

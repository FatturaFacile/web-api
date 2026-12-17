// <copyright file="ContainQmcNcrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Handles <see cref="ContainQmcNcrCommand"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="records">The non-conformities.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ContainQmcNcrCommandHandler(NcrBook book, IRepository<QualityNonconformity> records, IUnitOfWork unitOfWork)
    : IRequestHandler<ContainQmcNcrCommand, QmcNcrDto>
{
    /// <inheritdoc/>
    public Task<QmcNcrDto> Handle(ContainQmcNcrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcNcrDto> HandleCoreAsync(ContainQmcNcrCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        record.ContainmentAction = request.Action.Value;
        records.Update(record);
        await book.StartInvestigationAsync(record, cancellationToken).ConfigureAwait(false);

        var (detail, isNew) = await book.DetailOfAsync(record, cancellationToken).ConfigureAwait(false);
        detail.ContainmentDisposition = request.Disposition.Value;
        detail.ContainmentAppliedAt = book.Records.UtcNow;
        detail.QuantityAffected = request.QuantityAffected.Value ?? detail.QuantityAffected;
        detail.QuantityDefective = request.QuantityDefective.Value ?? detail.QuantityDefective;
        detail.EstimatedCost = request.EstimatedCost.Value ?? detail.EstimatedCost;
        if (new[] { QmcVocabulary.Draft, QmcVocabulary.Open, QmcVocabulary.UnderInvestigation }.Contains(detail.ExtendedStatus, StringComparer.Ordinal))
        {
            detail.ExtendedStatus = QmcVocabulary.ContainmentApplied;
        }

        await book.SaveAsync(detail, isNew, cancellationToken).ConfigureAwait(false);
        var audit = new Dictionary<string, object?>(StringComparer.Ordinal) { ["disposition"] = detail.ContainmentDisposition };
        await book.Records.Journal.LogAsync(record, "containment_applied", audit, from: null, to: null, cancellationToken).ConfigureAwait(false);
        await book.Records.Journal.AuditAsync("QMC_NCR_CONTAINMENT_APPLIED", record, audit, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(record.Id, cancellationToken).ConfigureAwait(false);
    }
}

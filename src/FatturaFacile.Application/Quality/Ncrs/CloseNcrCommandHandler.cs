// <copyright file="CloseNcrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.EightD;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.Quality.Procedures;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Handles <see cref="CloseNcrCommand"/>.</summary>
/// <param name="book">The NCR book.</param>
/// <param name="closer">The closing rules of non-conformities.</param>
/// <param name="approver">The approval rights.</param>
/// <param name="links">The NCRs of the 8D reports.</param>
/// <param name="reports">The 8D reports.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseNcrCommandHandler(
    NcrBook book,
    NonconformityCloser closer,
    ProcedureApproverAccess approver,
    IRepository<QmcEightDNcr> links,
    IRepository<QmcEightDReport> reports,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseNcrCommand, NcrDto>
{
    /// <inheritdoc />
    public Task<NcrDto> Handle(CloseNcrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NcrDto> HandleCoreAsync(CloseNcrCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await approver.EnsureCanApproveAsync(cancellationToken).ConfigureAwait(false);
        if (!string.Equals(NcrVocabulary.StatusOf(record.Status, record.Disposition), NcrVocabulary.Dispositioned, StringComparison.Ordinal))
        {
            throw InspectionErrors.NcrNotDispositioned();
        }

        await EnsureInvestigatedAsync(record, cancellationToken).ConfigureAwait(false);
        await closer.CloseAsync(record, record.ClosureNotes, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(record);
    }

    private async Task EnsureInvestigatedAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        if (!string.Equals(record.Severity, QualityVocabulary.Critical, StringComparison.Ordinal))
        {
            return;
        }

        var id = record.Id;
        var investigations = (await links.ListAsync(x => x.NcrId == id, cancellationToken).ConfigureAwait(false)).Select(x => x.EightDId).ToList();
        var closed = QualityEightDVocabulary.ClosedStatuses;
        if (!await reports.AnyAsync(x => investigations.Contains(x.Id) && closed.Contains(x.Status), cancellationToken).ConfigureAwait(false))
        {
            throw InspectionErrors.CriticalNcrRequiresEightD();
        }
    }
}

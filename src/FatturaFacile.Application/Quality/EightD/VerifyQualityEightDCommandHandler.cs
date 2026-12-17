// <copyright file="VerifyQualityEightDCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Application.QualityMaintenance.Inspections;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Handles <see cref="VerifyQualityEightDCommand"/> with the verification and closing of quality maintenance.</summary>
/// <param name="book">The 8D book.</param>
/// <param name="mediator">The mediator.</param>
/// <param name="approvers">The approval rights.</param>
/// <param name="nonconformities">The non-conformities.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyQualityEightDCommandHandler(QualityEightDBook book, ISender mediator, QmcApproverAccess approvers, IRepository<QualityNonconformity> nonconformities, IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyQualityEightDCommand, QualityEightDDto>
{
    /// <inheritdoc />
    public Task<QualityEightDDto> Handle(VerifyQualityEightDCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QualityEightDDto> HandleCoreAsync(VerifyQualityEightDCommand request, CancellationToken cancellationToken)
    {
        await approvers.EnsureCanApproveAsync(cancellationToken).ConfigureAwait(false);
        var report = await book.Reports.RequireActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (report.CurrentDiscipline < 8)
        {
            throw QmcErrors.EightDCloseNeedsD8();
        }

        var effective = string.Equals(request.Outcome.Value, QualityEightDVocabulary.Effective, StringComparison.Ordinal);
        var result = effective ? QualityVocabulary.Effective : QualityVocabulary.Ineffective;
        _ = await mediator.Send(new VerifyEightDEffectivenessCommand(request.Id, new Optional<string?>(result), request.Notes), cancellationToken).ConfigureAwait(false);
        if (effective)
        {
            await RecordRootCauseAsync(report, cancellationToken).ConfigureAwait(false);
            _ = await mediator.Send(new CloseEightDReportCommand(request.Id, default, request.Notes), cancellationToken).ConfigureAwait(false);
        }

        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }

    private async Task RecordRootCauseAsync(QmcEightDReport report, CancellationToken cancellationToken)
    {
        if (QualityEightDBook.RootCauseOf(report) is not { } cause)
        {
            return;
        }

        var linked = await book.Reports.LinkedAsync(report.Id, cancellationToken).ConfigureAwait(false);
        foreach (var record in linked.Where(x => string.IsNullOrWhiteSpace(x.RootCause) && QualityVocabulary.OpenStatuses.Contains(x.Status, StringComparer.Ordinal)))
        {
            record.RootCause = cause;
            nonconformities.Update(record);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}

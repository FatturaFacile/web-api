// <copyright file="DeleteRcaAnalysisCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Handles <see cref="DeleteRcaAnalysisCommand"/>.</summary>
/// <param name="book">The analyses.</param>
/// <param name="analyses">The analysis repository.</param>
/// <param name="actions">The corrective and preventive actions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRcaAnalysisCommandHandler(
    RcaBook book,
    IRepository<QualityRootCauseAnalysis> analyses,
    IRepository<QualityCapaAction> actions,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRcaAnalysisCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRcaAnalysisCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteRcaAnalysisCommand request, CancellationToken cancellationToken)
    {
        var (analysis, record) = await book.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (await actions.CountAsync(a => a.RootCauseAnalysisId == analysis.Id, cancellationToken).ConfigureAwait(false) > 0)
        {
            throw QualityErrors.AnalysisInUse();
        }

        analyses.Remove(analysis);
        await book.LogAsync(record, "rca_deleted", analysis, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

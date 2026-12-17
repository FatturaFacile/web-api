// <copyright file="ConcludeRcaAnalysisCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Handles <see cref="ConcludeRcaAnalysisCommand"/>.</summary>
/// <param name="book">The analyses.</param>
/// <param name="analyses">The analysis repository.</param>
/// <param name="records">The non-conformity repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConcludeRcaAnalysisCommandHandler(
    RcaBook book,
    IRepository<QualityRootCauseAnalysis> analyses,
    IRepository<QualityNonconformity> records,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConcludeRcaAnalysisCommand, RcaAnalysisDto>
{
    /// <inheritdoc/>
    public Task<RcaAnalysisDto> Handle(ConcludeRcaAnalysisCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RcaAnalysisDto> HandleCoreAsync(ConcludeRcaAnalysisCommand request, CancellationToken cancellationToken)
    {
        var (analysis, record) = await book.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var conclusion = request.RootCause.Value ?? analysis.RootCause;
        if (string.IsNullOrWhiteSpace(conclusion))
        {
            throw QualityErrors.ConclusionRequired();
        }

        analysis.Status = QualityVocabulary.Concluded;
        analysis.RootCause = conclusion;
        analysis.ConcludedAt = clock.UtcNow;
        analyses.Update(analysis);
        if (string.IsNullOrWhiteSpace(record.RootCause))
        {
            record.RootCause = conclusion;
            records.Update(record);
        }

        await book.AuditAsync("QMS_RCA_CONCLUDED", analysis, cancellationToken).ConfigureAwait(false);
        await book.LogAsync(record, "rca_concluded", analysis, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(analysis);
    }
}

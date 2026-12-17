// <copyright file="UpdateRcaAnalysisCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Handles <see cref="UpdateRcaAnalysisCommand"/>.</summary>
/// <param name="book">The analyses.</param>
/// <param name="analyses">The analysis repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRcaAnalysisCommandHandler(RcaBook book, IRepository<QualityRootCauseAnalysis> analyses, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRcaAnalysisCommand, RcaAnalysisDto>
{
    /// <inheritdoc/>
    public Task<RcaAnalysisDto> Handle(UpdateRcaAnalysisCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RcaAnalysisDto> HandleCoreAsync(UpdateRcaAnalysisCommand request, CancellationToken cancellationToken)
    {
        var (analysis, record) = await book.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        analysis.ProblemStatement = request.ProblemStatement.Or(analysis.ProblemStatement)!;
        analysis.RootCause = request.RootCause.Or(analysis.RootCause);
        analysis.VerificationNotes = request.VerificationNotes.Or(analysis.VerificationNotes);
        if (request.Content.Value is not null)
        {
            analysis.Content = RcaContent.Normalise(analysis.Method, request.Content.Value);
        }

        analyses.Update(analysis);
        await book.LogAsync(record, "rca_updated", analysis, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(analysis);
    }
}

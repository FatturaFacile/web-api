// <copyright file="CreateRcaAnalysisCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Handles <see cref="CreateRcaAnalysisCommand"/>.</summary>
/// <param name="records">The non-conformities.</param>
/// <param name="book">The analyses.</param>
/// <param name="analyses">The analysis repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRcaAnalysisCommandHandler(NonconformityBook records, RcaBook book, IRepository<QualityRootCauseAnalysis> analyses, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateRcaAnalysisCommand, RcaAnalysisDto>
{
    /// <inheritdoc/>
    public Task<RcaAnalysisDto> Handle(CreateRcaAnalysisCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RcaAnalysisDto> HandleCoreAsync(CreateRcaAnalysisCommand request, CancellationToken cancellationToken)
    {
        var record = await records.RequireOpenAsync(request.NonconformityId, cancellationToken).ConfigureAwait(false);
        var method = request.Method.Value!;
        var analysis = new QualityRootCauseAnalysis
        {
            NonconformityId = record.Id,
            Method = method,
            ProblemStatement = request.ProblemStatement.Value!,
            RootCause = request.RootCause.Value,
            VerificationNotes = request.VerificationNotes.Value,
            Content = RcaContent.Normalise(method, request.Content.Value),
        };
        await analyses.AddAsync(analysis, cancellationToken).ConfigureAwait(false);
        await records.Journal.AdvanceAsync(record, QualityVocabulary.RcaInProgress, [QualityVocabulary.Open, QualityVocabulary.Investigating, QualityVocabulary.Containment], cancellationToken).ConfigureAwait(false);
        await book.AuditAsync("QMS_RCA_OPENED", analysis, cancellationToken).ConfigureAwait(false);
        await book.LogAsync(record, "rca_opened", analysis, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(analysis);
    }
}

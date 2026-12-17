// <copyright file="GetNonconformityReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Analyses;
using FatturaFacile.Application.Quality.Evidence;
using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Builds the printable report of a non-conformity.</summary>
/// <param name="book">The non-conformities.</param>
/// <param name="renderer">The renderer.</param>
/// <param name="analyses">The root cause analyses.</param>
/// <param name="vault">The evidence.</param>
public sealed class GetNonconformityReportQueryHandler(NonconformityBook book, NonconformityReportRenderer renderer, RcaBook analyses, EvidenceVault vault) : IRequestHandler<GetNonconformityReportQuery, NonconformityReportDto>
{
    /// <inheritdoc/>
    public Task<NonconformityReportDto> Handle(GetNonconformityReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NonconformityReportDto> HandleCoreAsync(GetNonconformityReportQuery request, CancellationToken cancellationToken)
    {
        var record = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var actions = await book.ActionsAsync(record.Id, cancellationToken).ConfigureAwait(false);
        var timeline = await book.Journal.TimelineAsync(record.Id, cancellationToken).ConfigureAwait(false);
        var found = await analyses.OfAsync(record.Id, method: null, cancellationToken).ConfigureAwait(false);
        var evidence = await vault.OfAsync(record.Id, cancellationToken).ConfigureAwait(false);
        var content = await renderer.RenderAsync(record, actions, found, evidence, timeline, cancellationToken).ConfigureAwait(false);
        return new NonconformityReportDto(record.Number + ".pdf", content);
    }
}

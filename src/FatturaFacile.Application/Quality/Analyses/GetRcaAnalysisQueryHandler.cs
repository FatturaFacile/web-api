// <copyright file="GetRcaAnalysisQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Handles <see cref="GetRcaAnalysisQuery"/>.</summary>
/// <param name="book">The analyses.</param>
public sealed class GetRcaAnalysisQueryHandler(RcaBook book) : IRequestHandler<GetRcaAnalysisQuery, RcaAnalysisDto>
{
    /// <inheritdoc/>
    public Task<RcaAnalysisDto> Handle(GetRcaAnalysisQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RcaAnalysisDto> HandleCoreAsync(GetRcaAnalysisQuery request, CancellationToken cancellationToken) =>
        book.Describe(await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
}

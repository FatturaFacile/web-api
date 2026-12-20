// <copyright file="GetOcrJobQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Handles <see cref="GetOcrJobQuery"/>.</summary>
/// <param name="finder">The job finder.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetOcrJobQueryHandler(OcrJobFinder finder, OcrJobPresenter presenter) : IRequestHandler<GetOcrJobQuery, OcrJobDetailDto>
{
    /// <inheritdoc/>
    public Task<OcrJobDetailDto> Handle(GetOcrJobQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OcrJobDetailDto> HandleCoreAsync(GetOcrJobQuery request, CancellationToken cancellationToken)
    {
        var job = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(job, cancellationToken).ConfigureAwait(false);
    }
}

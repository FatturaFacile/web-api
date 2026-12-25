// <copyright file="PreviewRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="PreviewRunQuery"/>.</summary>
/// <param name="simulator">The simulator.</param>
/// <param name="views">The views.</param>
public sealed class PreviewRunQueryHandler(RunSimulator simulator, RunViews views)
    : IRequestHandler<PreviewRunQuery, RunPreviewDto>
{
    /// <inheritdoc/>
    public Task<RunPreviewDto> Handle(PreviewRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunPreviewDto> HandleCoreAsync(PreviewRunQuery request, CancellationToken cancellationToken)
    {
        var context = await simulator.ResolveAsync(request.Input, cancellationToken).ConfigureAwait(false);
        var allocation = await simulator.ComputeAsync(context, exceptRunId: null, cancellationToken).ConfigureAwait(false);
        return await views.PreviewAsync(context, allocation, cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="PreviewPickingWaveDraftQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.PickingWaveRules;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Handles <see cref="PreviewPickingWaveDraftQuery"/>.</summary>
/// <param name="resolver">The plan resolver.</param>
/// <param name="builder">The preview builder.</param>
public sealed class PreviewPickingWaveDraftQueryHandler(PickingWavePlanResolver resolver, PickingWavePreviewBuilder builder)
    : IRequestHandler<PreviewPickingWaveDraftQuery, PickingWavePreviewDto>
{
    /// <inheritdoc />
    public Task<PickingWavePreviewDto> Handle(PreviewPickingWaveDraftQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingWavePreviewDto> HandleCoreAsync(PreviewPickingWaveDraftQuery request, CancellationToken cancellationToken)
    {
        var input = await resolver.ResolveAsync(request.Filters, cancellationToken).ConfigureAwait(false);
        return await builder.BuildAsync(input.Criteria, input.Strategy, request.Filters.CartId.Value, cancellationToken).ConfigureAwait(false);
    }
}

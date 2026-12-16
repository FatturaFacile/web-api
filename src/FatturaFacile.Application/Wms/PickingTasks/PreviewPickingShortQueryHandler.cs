// <copyright file="PreviewPickingShortQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Handles <see cref="PreviewPickingShortQuery"/>.</summary>
/// <param name="execution">The pick run.</param>
public sealed class PreviewPickingShortQueryHandler(PickExecutionService execution) : IRequestHandler<PreviewPickingShortQuery, PickingShortPreviewDto>
{
    /// <inheritdoc />
    public Task<PickingShortPreviewDto> Handle(PreviewPickingShortQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingShortPreviewDto> HandleCoreAsync(PreviewPickingShortQuery query, CancellationToken cancellationToken)
    {
        var line = await execution.LineAsync(query.LineId, cancellationToken).ConfigureAwait(false);
        return await execution.PreviewShortAsync(line, query.Quantity.Value!.Value, cancellationToken).ConfigureAwait(false);
    }
}

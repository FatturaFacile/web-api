// <copyright file="ScanPickingTaskLineQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Handles <see cref="ScanPickingTaskLineQuery"/>.</summary>
/// <param name="execution">The pick run.</param>
/// <param name="checker">The scan checker.</param>
public sealed class ScanPickingTaskLineQueryHandler(PickExecutionService execution, PickingScanChecker checker)
    : IRequestHandler<ScanPickingTaskLineQuery, PickingScanResultDto>
{
    /// <inheritdoc />
    public Task<PickingScanResultDto> Handle(ScanPickingTaskLineQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingScanResultDto> HandleCoreAsync(ScanPickingTaskLineQuery query, CancellationToken cancellationToken)
    {
        var line = await execution.LineAsync(query.LineId, cancellationToken).ConfigureAwait(false);
        return await checker.CheckAsync(line, query.Step.Value!, query.Barcode.Value!, cancellationToken).ConfigureAwait(false);
    }
}

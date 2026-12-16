// <copyright file="VentilatePackingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Handles <see cref="VentilatePackingQuery"/>.</summary>
/// <param name="ventilation">The put-wall lookup.</param>
public sealed class VentilatePackingQueryHandler(PackingVentilationService ventilation) : IRequestHandler<VentilatePackingQuery, VentilationDto>
{
    /// <inheritdoc />
    public Task<VentilationDto> Handle(VentilatePackingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ventilation.FindAsync(request.WaveId.Value!.Value, request.Barcode.Value!, cancellationToken);
    }
}

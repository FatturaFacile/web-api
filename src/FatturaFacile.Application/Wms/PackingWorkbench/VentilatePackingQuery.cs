// <copyright file="VentilatePackingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Which orders of a wave a scanned product belongs to, with the units each still needs ("POST /api/v1/wms/packing/ventilation");
/// nothing is changed.
/// </summary>
public sealed record VentilatePackingQuery : IQuery<VentilationDto>
{
    /// <summary>Gets the wave.</summary>
    public Optional<Guid?> WaveId { get; init; }

    /// <summary>Gets the scanned text.</summary>
    public Optional<string?> Barcode { get; init; }
}

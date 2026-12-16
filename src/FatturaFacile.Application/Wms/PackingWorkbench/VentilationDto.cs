// <copyright file="VentilationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Which orders of a wave a scanned product belongs to (batch put-wall).
/// </summary>
/// <param name="StockItemId">The item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="Targets">The orders that still need the item.</param>
public sealed record VentilationDto(Guid StockItemId, string Sku, string Name, IReadOnlyList<VentilationTargetDto> Targets);

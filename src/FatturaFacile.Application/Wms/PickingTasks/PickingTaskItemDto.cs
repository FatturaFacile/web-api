// <copyright file="PickingTaskItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>The item of a pick stop.</summary>
/// <param name="Id">The stock item.</param>
/// <param name="Sku">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Barcode">The EAN-13 barcode, else the custom one.</param>
public sealed record PickingTaskItemDto(Guid Id, string Sku, string Name, string? Barcode);

// <copyright file="PickingTaskBinDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>The bin of a pick stop.</summary>
/// <param name="Id">The bin.</param>
/// <param name="Code">The code.</param>
/// <param name="Barcode">The barcode.</param>
public sealed record PickingTaskBinDto(Guid Id, string Code, string? Barcode);

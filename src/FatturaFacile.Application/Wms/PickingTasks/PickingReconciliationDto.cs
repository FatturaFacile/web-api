// <copyright file="PickingReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>What closing a stop short did to the stock.</summary>
/// <param name="Reference">The number of the stock adjustment, if one was posted.</param>
/// <param name="Adjusted">The units taken off the book stock of the bin.</param>
/// <param name="Reallocatable">The units other bins could cover.</param>
public sealed record PickingReconciliationDto(string? Reference, decimal Adjusted, decimal Reallocatable);

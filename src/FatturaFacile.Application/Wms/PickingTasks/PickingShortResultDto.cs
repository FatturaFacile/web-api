// <copyright file="PickingShortResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>A stop closed short with what it did to the stock.</summary>
/// <param name="Line">The stop.</param>
/// <param name="Reconciliation">The correction of the stock.</param>
public sealed record PickingShortResultDto(PickingTaskLineDto Line, PickingReconciliationDto Reconciliation);

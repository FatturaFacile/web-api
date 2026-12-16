// <copyright file="PickingScanResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>The answer to one scan of the guided sequence of a stop.</summary>
/// <param name="Valid">Whether the scan matches the stop.</param>
/// <param name="Step">The step that was scanned.</param>
/// <param name="NextStep">The step to scan next; the same step after a wrong scan; null when the sequence is over.</param>
/// <param name="Reason">Why the scan is wrong.</param>
public sealed record PickingScanResultDto(bool Valid, string Step, string? NextStep, string? Reason);

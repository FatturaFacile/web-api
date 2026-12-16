// <copyright file="StepDownTargetFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>The filter of a step on its receivers: only the listed centers and/or only the listed categories receive.</summary>
/// <param name="CenterIds">The centers that may receive, or null or empty for all.</param>
/// <param name="Categories">The categories that may receive, or null or empty for all.</param>
public sealed record StepDownTargetFilter(IReadOnlyList<Guid>? CenterIds, IReadOnlyList<string>? Categories);

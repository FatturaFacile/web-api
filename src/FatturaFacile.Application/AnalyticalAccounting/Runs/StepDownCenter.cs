// <copyright file="StepDownCenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>What the engine needs to know about a center.</summary>
/// <param name="ParentId">The parent center, or null for a root.</param>
/// <param name="IsActive">Whether the center is active; an inactive center receives nothing.</param>
/// <param name="Category">The category, matched by the filter of a step.</param>
public sealed record StepDownCenter(Guid? ParentId, bool IsActive, string Category);

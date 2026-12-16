// <copyright file="HierarchyNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>The part of a center the tree rules look at.</summary>
/// <param name="ParentId">The parent, or null for a root.</param>
/// <param name="CenterType">The type, COST_CENTER or PROFIT_CENTER.</param>
/// <param name="ValidFrom">The first day the center is valid.</param>
/// <param name="ValidTo">The last day the center is valid.</param>
public sealed record HierarchyNode(Guid? ParentId, string CenterType, DateOnly? ValidFrom, DateOnly? ValidTo);

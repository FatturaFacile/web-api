// <copyright file="GetCostCenterTreeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Gets the tree of the cost centers with their figures of a fiscal year (Laravel "view=tree").</summary>
/// <param name="FiscalYear">The fiscal year (2000 to 2100), required.</param>
/// <param name="FromMonth">The first month (1 to 12), January when absent.</param>
/// <param name="ToMonth">The last month (1 to 12), December when absent.</param>
public sealed record GetCostCenterTreeQuery(string? FiscalYear, string? FromMonth, string? ToMonth) : IQuery<IReadOnlyList<CostCenterTreeNodeDto>>;

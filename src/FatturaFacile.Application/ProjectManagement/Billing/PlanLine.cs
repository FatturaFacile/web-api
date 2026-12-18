// <copyright file="PlanLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>One line of a time and materials draft with the rows it bills.</summary>
/// <param name="Line">The line as the customer sees it.</param>
/// <param name="TimeEntries">The hours it bills.</param>
/// <param name="CostEntries">The costs it bills.</param>
public sealed record PlanLine(TimeAndMaterialsLineDto Line, IReadOnlyList<Guid> TimeEntries, IReadOnlyList<Guid> CostEntries);

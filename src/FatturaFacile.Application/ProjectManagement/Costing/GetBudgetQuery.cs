// <copyright file="GetBudgetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>The budget of a project with its report.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetBudgetQuery(Guid ProjectId) : IQuery<BudgetDto>;

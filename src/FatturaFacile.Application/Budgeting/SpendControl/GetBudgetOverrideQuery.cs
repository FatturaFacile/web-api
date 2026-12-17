// <copyright file="GetBudgetOverrideQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Shows an override request.</summary>
/// <param name="Id">The override.</param>
public sealed record GetBudgetOverrideQuery(Guid Id) : IQuery<BudgetOverrideDto>;

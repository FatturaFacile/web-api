// <copyright file="GetBudgetVersionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Gets a version with its approval trail.</summary>
/// <param name="Id">The version.</param>
public sealed record GetBudgetVersionQuery(Guid Id) : IQuery<BudgetVersionDto>;

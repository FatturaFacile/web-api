// <copyright file="BudgetDimension.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The code and name of an account, cost center or project.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="IsRevenue">Whether it is a revenue account.</param>
public sealed record BudgetDimension(string Code, string Name, bool IsRevenue = false);

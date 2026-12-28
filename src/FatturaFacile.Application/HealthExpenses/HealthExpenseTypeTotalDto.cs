// <copyright file="HealthExpenseTypeTotalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>The total of one expense type.</summary>
/// <param name="ExpenseType">The expense type.</param>
/// <param name="Count">The number of expenses.</param>
/// <param name="TotalAmount">The total amount.</param>
public sealed record HealthExpenseTypeTotalDto(string ExpenseType, int Count, decimal TotalAmount);

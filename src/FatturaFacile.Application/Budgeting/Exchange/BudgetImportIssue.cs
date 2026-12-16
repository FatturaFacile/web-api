// <copyright file="BudgetImportIssue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>A problem of a row, before it is translated.</summary>
/// <param name="Row">The row.</param>
/// <param name="Field">The column.</param>
/// <param name="Key">The translation key, after "budgetingApi.import.".</param>
/// <param name="Fallback">The English text.</param>
/// <param name="Value">The value of the ":value" placeholder.</param>
public sealed record BudgetImportIssue(int Row, string Field, string Key, string Fallback, string? Value = null);

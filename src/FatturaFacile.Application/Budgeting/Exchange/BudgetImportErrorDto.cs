// <copyright file="BudgetImportErrorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>A problem of a row of an import.</summary>
/// <param name="Row">The row of the file, the header being 1.</param>
/// <param name="Field">The column.</param>
/// <param name="Message">The problem.</param>
public sealed record BudgetImportErrorDto(int Row, string Field, string Message);

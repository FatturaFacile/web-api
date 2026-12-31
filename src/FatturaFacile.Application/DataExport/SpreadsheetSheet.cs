// <copyright file="SpreadsheetSheet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Exchange;

namespace FatturaFacile.Application.DataExport;

/// <summary>The headers and data rows of an uploaded file.</summary>
/// <param name="Headers">The headers.</param>
/// <param name="Rows">The data rows.</param>
public sealed record SpreadsheetSheet(IReadOnlyList<string> Headers, IReadOnlyList<BudgetSheetRow> Rows);

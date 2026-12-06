// <copyright file="ExportPayablesAgingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Exports the payables aging, with its detail lines, as a PDF or an Excel workbook.
/// </summary>
/// <param name="Filter">The raw query string.</param>
/// <param name="Spreadsheet"><see langword="true"/> for the workbook, <see langword="false"/> for the PDF.</param>
public sealed record ExportPayablesAgingQuery(PayablesAgingFilter Filter, bool Spreadsheet) : IQuery<PayablesFile>;

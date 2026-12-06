// <copyright file="ExportCustomerStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Builds the statement of a customer and renders it as a document.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="Filter">The validated filters (from, to, currency).</param>
/// <param name="Spreadsheet"><see langword="true"/> for a spreadsheet, <see langword="false"/> for a PDF.</param>
public sealed record ExportCustomerStatementQuery(Guid CustomerId, ReceivablesFilter Filter, bool Spreadsheet) : IQuery<StatementFile>;

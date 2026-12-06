// <copyright file="GetReceivablesAgingReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Builds the receivables aging report by installment (Laravel "SalesReportService::receivablesAging").
/// </summary>
/// <param name="AsOf">The raw report date ("yyyy-MM-dd"); today when empty.</param>
/// <param name="CustomerId">Restricts the report to a customer.</param>
public sealed record GetReceivablesAgingReportQuery(string? AsOf = null, Guid? CustomerId = null) : IQuery<ReceivablesAgingReportDto>;

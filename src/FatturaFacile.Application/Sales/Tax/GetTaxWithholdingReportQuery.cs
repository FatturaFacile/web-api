// <copyright file="GetTaxWithholdingReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The withholdings of the supplier invoices paid in a year.
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="Format">"json" (default) or "csv".</param>
public sealed record GetTaxWithholdingReportQuery(int? Year, string? Format) : IQuery<TaxWithholdingReportDto>;

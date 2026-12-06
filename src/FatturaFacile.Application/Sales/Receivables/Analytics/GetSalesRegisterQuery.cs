// <copyright file="GetSalesRegisterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Builds the sales register of a period (Laravel "SalesReportService::salesRegister").
/// </summary>
/// <param name="From">The raw first day ("yyyy-MM-dd"); required.</param>
/// <param name="To">The raw last day ("yyyy-MM-dd"); required, not before the first day and at most a year after it.</param>
/// <param name="DocumentType">Keeps only the documents of that fiscal type (for example "TD01").</param>
public sealed record GetSalesRegisterQuery(string? From, string? To, string? DocumentType = null) : IQuery<SalesRegisterDto>;

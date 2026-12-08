// <copyright file="GetStampDutyQuarterlyReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The virtual stamp duty of a quarter.
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="Quarter">The quarter.</param>
/// <param name="Format">"json" (default) or "csv".</param>
public sealed record GetStampDutyQuarterlyReportQuery(int? Year, int? Quarter, string? Format) : IQuery<StampDutyReportDto>;

// <copyright file="LeaseMaturityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Reports;

/// <summary>The maturity analysis of the lease liabilities (IFRS 16.58 and 16.53).</summary>
/// <param name="AsOf">The date, today when empty (yyyy-MM-dd).</param>
/// <param name="Currency">Restricts to one currency.</param>
public sealed record LeaseMaturityQuery(string? AsOf, string? Currency) : IQuery<LeaseMaturityReportDto>;

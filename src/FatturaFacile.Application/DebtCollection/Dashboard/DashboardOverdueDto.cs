// <copyright file="DashboardOverdueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dashboard;

/// <summary>The overdue positions of one currency and jurisdiction.</summary>
/// <param name="Currency">The currency.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="Amount">The overdue amount.</param>
/// <param name="Items">The number of open items.</param>
public sealed record DashboardOverdueDto(string Currency, string Jurisdiction, decimal Amount, int Items);

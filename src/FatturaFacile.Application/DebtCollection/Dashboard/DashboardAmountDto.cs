// <copyright file="DashboardAmountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dashboard;

/// <summary>An amount in a currency.</summary>
/// <param name="Currency">The currency.</param>
/// <param name="Amount">The amount.</param>
public sealed record DashboardAmountDto(string Currency, decimal Amount);

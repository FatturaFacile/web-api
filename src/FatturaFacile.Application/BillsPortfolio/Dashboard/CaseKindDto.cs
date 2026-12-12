// <copyright file="CaseKindDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Dashboard;

/// <summary>The open cases of a kind.</summary>
/// <param name="Count">The number.</param>
/// <param name="Amount">The nominal.</param>
/// <param name="Recharged">The costs to recharge.</param>
public sealed record CaseKindDto(int Count, decimal Amount, decimal Recharged);

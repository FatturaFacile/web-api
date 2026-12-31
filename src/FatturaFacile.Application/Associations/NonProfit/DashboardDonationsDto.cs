// <copyright file="DashboardDonationsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>The donation totals of the year.</summary>
/// <param name="Deductible">The deductible money donations.</param>
/// <param name="NonDeductible">The donations that are not deductible.</param>
/// <param name="Count">The number of donations.</param>
public sealed record DashboardDonationsDto(decimal Deductible, decimal NonDeductible, int Count);

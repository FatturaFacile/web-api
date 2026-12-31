// <copyright file="DashboardDuesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>The dues of the fee campaigns of the year.</summary>
/// <param name="Billed">The billed total.</param>
/// <param name="Collected">The collected total.</param>
/// <param name="Campaigns">The number of campaigns.</param>
public sealed record DashboardDuesDto(decimal Billed, decimal Collected, int Campaigns);

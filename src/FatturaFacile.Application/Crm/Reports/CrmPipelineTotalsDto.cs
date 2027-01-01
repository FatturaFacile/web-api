// <copyright file="CrmPipelineTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>All open deals.</summary>
/// <param name="Opportunities">The number of deals.</param>
/// <param name="Amount">The amount.</param>
/// <param name="WeightedAmount">The amount weighted by probability.</param>
public sealed record CrmPipelineTotalsDto(int Opportunities, string Amount, string WeightedAmount);

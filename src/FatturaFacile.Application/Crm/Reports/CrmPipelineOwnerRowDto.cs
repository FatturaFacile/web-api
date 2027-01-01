// <copyright file="CrmPipelineOwnerRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>The open deals of an owner.</summary>
/// <param name="OwnerUserId">The owner.</param>
/// <param name="OwnerName">The name.</param>
/// <param name="Opportunities">The number of deals.</param>
/// <param name="Amount">The amount.</param>
/// <param name="WeightedAmount">The amount weighted by probability.</param>
public sealed record CrmPipelineOwnerRowDto(Guid? OwnerUserId, string? OwnerName, int Opportunities, string Amount, string WeightedAmount);

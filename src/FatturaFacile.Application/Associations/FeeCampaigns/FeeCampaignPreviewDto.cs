// <copyright file="FeeCampaignPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>The preview of a fee run.</summary>
/// <param name="Rows">What every member would be charged.</param>
/// <param name="Members">The number of members.</param>
/// <param name="Total">The total amount.</param>
public sealed record FeeCampaignPreviewDto(IReadOnlyList<FeeCampaignPreviewRowDto> Rows, int Members, decimal Total);

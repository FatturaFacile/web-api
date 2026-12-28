// <copyright file="CampaignPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>Whom a campaign would reach now.</summary>
/// <param name="Total">The members of the segment.</param>
/// <param name="Deliverable">The members that would be written to.</param>
/// <param name="Suppressed">The others, by reason.</param>
public sealed record CampaignPreviewDto(int Total, int Deliverable, IReadOnlyDictionary<string, int> Suppressed);

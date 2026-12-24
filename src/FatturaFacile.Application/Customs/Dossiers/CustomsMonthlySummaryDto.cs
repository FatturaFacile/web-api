// <copyright file="CustomsMonthlySummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>The dossiers a customer opened in a month.</summary>
/// <param name="ContactId">The customer.</param>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="RevenueTotal">The revenue of the dossiers.</param>
/// <param name="Dossiers">The dossiers, by number.</param>
public sealed record CustomsMonthlySummaryDto(Guid ContactId, int Year, int Month, decimal RevenueTotal, IReadOnlyList<CustomsMonthlySummaryRowDto> Dossiers);

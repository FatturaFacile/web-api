// <copyright file="NetworkFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Network;

/// <summary>The figures of the consenting affiliates.</summary>
/// <param name="Affiliates">The affiliates.</param>
/// <param name="Totals">The sums.</param>
public sealed record NetworkFiguresDto(IReadOnlyList<NetworkAffiliateFiguresDto> Affiliates, NetworkFiguresCountsDto Totals);

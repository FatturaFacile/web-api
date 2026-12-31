// <copyright file="NetworkAffiliateFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Network;

/// <summary>The figures of one affiliate.</summary>
/// <param name="TenantId">The affiliate.</param>
/// <param name="Name">The name.</param>
/// <param name="Figures">The counts.</param>
public sealed record NetworkAffiliateFiguresDto(Guid TenantId, string Name, NetworkFiguresCountsDto Figures);

// <copyright file="NoisyNeighborDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The share of database time of a company.</summary>
/// <param name="TenantId">The company.</param>
/// <param name="TenantName">Its name.</param>
/// <param name="Requests">The sampled requests.</param>
/// <param name="DbMs">The database time.</param>
/// <param name="SharePct">The share of all companies, percent.</param>
/// <param name="Flagged">Whether it is above the alert threshold.</param>
public sealed record NoisyNeighborDto(Guid TenantId, string? TenantName, int Requests, double DbMs, double SharePct, bool Flagged);

// <copyright file="ConsortiumMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The consortium member dto.</summary>
/// <param name="Id">The id.</param>
/// <param name="ConsortiumId">The consortium id.</param>
/// <param name="ConsortiumCode">The consortium code.</param>
/// <param name="ConsortiumName">The consortium name.</param>
/// <param name="MemberTenantId">The member tenant id.</param>
/// <param name="MemberName">The member name.</param>
/// <param name="Status">The status.</param>
/// <param name="SharePct">The share pct.</param>
/// <param name="IsCoordinator">The is coordinator.</param>
/// <param name="InvitedAt">The invited at.</param>
/// <param name="ConsentedAt">The consented at.</param>
/// <param name="WithdrawnAt">The withdrawn at.</param>
public sealed record ConsortiumMemberDto(
    Guid Id,
    Guid ConsortiumId,
    string? ConsortiumCode,
    string? ConsortiumName,
    Guid MemberTenantId,
    string? MemberName,
    string Status,
    decimal? SharePct,
    bool IsCoordinator,
    DateTime? InvitedAt,
    DateTime? ConsentedAt,
    DateTime? WithdrawnAt);

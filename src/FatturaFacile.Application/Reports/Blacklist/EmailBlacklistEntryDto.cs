// <copyright file="EmailBlacklistEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.Blacklist;

/// <summary>
/// An address of the e-mail suppression list as the API returns it.
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="TenantId">The company, or null for a global entry.</param>
/// <param name="IsGlobal">Whether the entry is global (read-only for the companies).</param>
/// <param name="Email">The address.</param>
/// <param name="Reason">The reason.</param>
/// <param name="Notes">The note.</param>
/// <param name="CreatedAt">When the entry was first added.</param>
public sealed record EmailBlacklistEntryDto(
    Guid Id,
    Guid? TenantId,
    bool IsGlobal,
    string Email,
    string Reason,
    string? Notes,
    DateTime? CreatedAt);

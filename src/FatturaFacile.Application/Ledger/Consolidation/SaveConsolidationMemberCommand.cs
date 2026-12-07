// <copyright file="SaveConsolidationMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Adds a company to a consolidation group ("POST .../groups/{id}/members") or replaces the terms of a member
/// ("PUT .../groups/{id}/members/{memberId}"), like Laravel "StoreConsolidationMemberRequest": the tenant is required to add and
/// prohibited to change, the ownership and the method are required by both.
/// </summary>
/// <param name="GroupId">The group.</param>
/// <param name="MemberId">The member to change, or <see langword="null"/> to add one.</param>
public sealed record SaveConsolidationMemberCommand(Guid GroupId, Guid? MemberId = null) : ICommand<ConsolidationGroupDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the tenant of the company (an addition only).
    /// </summary>
    public Guid? MemberTenantId { get; init; }

    /// <summary>
    /// Gets the share the group owns, in percent above 0 and up to 100 with at most four decimals.
    /// </summary>
    public decimal? OwnershipPercentage { get; init; }

    /// <summary>
    /// Gets the consolidation method: full, proportional or equity.
    /// </summary>
    public string? ConsolidationMethod { get; init; }

    /// <summary>
    /// Gets the member that holds the shares.
    /// </summary>
    public Guid? HolderTenantId { get; init; }

    /// <summary>
    /// Gets the shift of the fiscal year, from -11 to 11 months; none means 0.
    /// </summary>
    public int? FiscalYearOffsetMonths { get; init; }

    /// <summary>
    /// Gets the fiscal basis: own_year or interim_twelve_months; none means own_year.
    /// </summary>
    public string? ConsolidationBasis { get; init; }

    /// <summary>
    /// Gets the tax rate in percent from 0 to 100 with at most four decimals.
    /// </summary>
    public decimal? TaxRate { get; init; }
}

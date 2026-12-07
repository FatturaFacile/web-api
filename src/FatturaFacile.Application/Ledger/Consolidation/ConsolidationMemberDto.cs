// <copyright file="ConsolidationMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// A member of a consolidation group as the API returns it (Laravel "ConsolidationGroupResource" members).
/// </summary>
/// <param name="Id">The identifier of the membership.</param>
/// <param name="MemberTenantId">The tenant of the company.</param>
/// <param name="Name">The name of the company.</param>
/// <param name="OwnershipPercentage">The share the group owns, with four decimals.</param>
/// <param name="ConsolidationMethod">The consolidation method: full, proportional or equity.</param>
/// <param name="IsParent">Whether the company is the parent of the group.</param>
/// <param name="HolderTenantId">The member that holds the shares, if any.</param>
/// <param name="FiscalYearOffsetMonths">The shift of the fiscal year in months.</param>
/// <param name="TaxRate">The tax rate with four decimals, if any.</param>
/// <param name="ConsolidationBasis">The fiscal basis: own_year or interim_twelve_months.</param>
public sealed record ConsolidationMemberDto(
    Guid Id,
    Guid MemberTenantId,
    string? Name,
    string OwnershipPercentage,
    string ConsolidationMethod,
    bool IsParent,
    Guid? HolderTenantId,
    int FiscalYearOffsetMonths,
    string? TaxRate,
    string ConsolidationBasis)
{
    /// <summary>
    /// Builds the DTO of a member.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <param name="name">The name of the member tenant, when it is known.</param>
    /// <returns>The DTO.</returns>
    public static ConsolidationMemberDto From(ConsolidationMember member, string? name)
    {
        ArgumentNullException.ThrowIfNull(member);
        return new ConsolidationMemberDto(
            member.Id,
            member.MemberTenantId,
            name,
            AccrualAmounts.Text4(member.OwnershipPercentage),
            member.ConsolidationMethod,
            member.IsParent,
            member.HolderTenantId,
            member.FiscalYearOffsetMonths,
            member.TaxRate is { } rate ? AccrualAmounts.Text4(rate) : null,
            member.ConsolidationBasis);
    }
}

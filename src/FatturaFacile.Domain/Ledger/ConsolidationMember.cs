// <copyright file="ConsolidationMember.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A company of a consolidation group (Laravel "ConsolidationMember", table "gl_consolidation_members"): the tenant that is consolidated,
/// the share the group owns of it, how it is consolidated and on which fiscal basis.
/// </summary>
/// <param name="groupId">The group.</param>
/// <param name="memberTenantId">The tenant of the company.</param>
/// <param name="ownershipPercentage">The share the group owns, in percent above 0 and up to 100.</param>
/// <param name="consolidationMethod">The consolidation method, see <see cref="ConsolidationVocabulary.ConsolidationMethods"/>.</param>
public sealed class ConsolidationMember(Guid groupId, Guid memberTenantId, decimal ownershipPercentage, string consolidationMethod) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The largest ownership, in percent.
    /// </summary>
    public const decimal MaxPercentage = 100m;

    /// <summary>
    /// The largest shift of the fiscal year, in months.
    /// </summary>
    public const int MaxOffsetMonths = 11;

    /// <summary>
    /// The number of decimals of the percentages.
    /// </summary>
    public const int PercentageDecimals = 4;

    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the group.
    /// </summary>
    public Guid GroupId { get; } = groupId;

    /// <summary>
    /// Gets the tenant of the company.
    /// </summary>
    public Guid MemberTenantId { get; } = memberTenantId;

    /// <summary>
    /// Gets the share the group owns, in percent.
    /// </summary>
    public decimal OwnershipPercentage { get; private set; } = Percentage(ownershipPercentage, nameof(ownershipPercentage));

    /// <summary>
    /// Gets the consolidation method.
    /// </summary>
    public string ConsolidationMethod { get; private set; } = ConsolidationVocabulary.Require(ConsolidationVocabulary.ConsolidationMethods, consolidationMethod, nameof(consolidationMethod));

    /// <summary>
    /// Gets a value indicating whether the company is the parent of the group.
    /// </summary>
    public bool IsParent { get; private set; }

    /// <summary>
    /// Gets the member that holds the shares, when they are not held by the parent.
    /// </summary>
    public Guid? HolderTenantId { get; private set; }

    /// <summary>
    /// Gets the shift of the fiscal year of the company against the group, in months.
    /// </summary>
    public int FiscalYearOffsetMonths { get; private set; }

    /// <summary>
    /// Gets the tax rate of the company, in percent.
    /// </summary>
    public decimal? TaxRate { get; private set; }

    /// <summary>
    /// Gets the fiscal basis, see <see cref="ConsolidationVocabulary.ConsolidationBases"/>.
    /// </summary>
    public string ConsolidationBasis { get; private set; } = ConsolidationVocabulary.BasisOwnYear;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Marks the company as the parent of the group or not.
    /// </summary>
    /// <param name="parent">Whether the company is the parent.</param>
    public void MarkParent(bool parent) => IsParent = parent;

    /// <summary>
    /// Replaces the terms of the membership.
    /// </summary>
    /// <param name="ownership">The share the group owns, in percent above 0 and up to 100.</param>
    /// <param name="method">The consolidation method.</param>
    /// <param name="holderTenantId">The member that holds the shares, if any.</param>
    /// <param name="offsetMonths">The shift of the fiscal year, from -11 to 11 months.</param>
    /// <param name="basis">The fiscal basis.</param>
    /// <param name="taxRate">The tax rate in percent from 0 to 100, or <see langword="null"/> for none.</param>
    /// <exception cref="ArgumentOutOfRangeException">The shift of the fiscal year or the tax rate is out of range.</exception>
    public void Reconfigure(decimal ownership, string method, Guid? holderTenantId, int offsetMonths, string basis, decimal? taxRate)
    {
        OwnershipPercentage = Percentage(ownership, nameof(ownership));
        ConsolidationMethod = ConsolidationVocabulary.Require(ConsolidationVocabulary.ConsolidationMethods, method, nameof(method));
        HolderTenantId = holderTenantId;
        FiscalYearOffsetMonths = offsetMonths is >= -MaxOffsetMonths and <= MaxOffsetMonths
            ? offsetMonths
            : throw new ArgumentOutOfRangeException(nameof(offsetMonths), offsetMonths, "The shift is -11 to 11 months.");
        ConsolidationBasis = ConsolidationVocabulary.Require(ConsolidationVocabulary.ConsolidationBases, basis, nameof(basis));
        TaxRate = taxRate is null or (>= 0 and <= MaxPercentage)
            ? taxRate
            : throw new ArgumentOutOfRangeException(nameof(taxRate), taxRate, "The rate is 0 to 100 percent.");
    }

    private static decimal Percentage(decimal value, string parameterName) =>
        value is > 0 and <= MaxPercentage
            ? value
            : throw new ArgumentOutOfRangeException(parameterName, value, "The ownership is above 0 and up to 100 percent.");
}

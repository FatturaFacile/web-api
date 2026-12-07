// <copyright file="ConsolidationGoodwillImpairment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// An impairment of the goodwill of an acquisition (Laravel "ConsolidationGoodwillImpairment", table "gl_consolidation_goodwill_impairments"):
/// the amount written off in one fiscal year.
/// </summary>
/// <param name="acquisitionId">The acquisition.</param>
/// <param name="fiscalYear">The fiscal year, from 1900 to 2200.</param>
/// <param name="amount">The amount written off, above 0.</param>
public sealed class ConsolidationGoodwillImpairment(Guid acquisitionId, int fiscalYear, decimal amount) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The first fiscal year that is accepted.
    /// </summary>
    public const int MinYear = 1900;

    /// <summary>
    /// The last fiscal year that is accepted.
    /// </summary>
    public const int MaxYear = 2200;

    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the acquisition.
    /// </summary>
    public Guid AcquisitionId { get; } = acquisitionId;

    /// <summary>
    /// Gets the fiscal year.
    /// </summary>
    public int FiscalYear { get; } = fiscalYear is >= MinYear and <= MaxYear
        ? fiscalYear
        : throw new ArgumentOutOfRangeException(nameof(fiscalYear), fiscalYear, "The fiscal year is 1900 to 2200.");

    /// <summary>
    /// Gets the amount written off.
    /// </summary>
    public decimal Amount { get; } = amount > 0
        ? amount
        : throw new ArgumentOutOfRangeException(nameof(amount), amount, "The amount is above 0.");

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

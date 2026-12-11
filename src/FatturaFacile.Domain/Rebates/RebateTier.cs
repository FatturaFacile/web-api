// <copyright file="RebateTier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// A step of the rebate scale, table "rebate_tiers" (Laravel "RebateTier"): from the threshold of cumulative volume the rate applies.
/// </summary>
public sealed class RebateTier : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RebateTier"/> class.
    /// </summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="thresholdAmount">The cumulative volume from which the tier applies.</param>
    /// <param name="ratePercent">The rate in percent.</param>
    /// <param name="flatAmount">The flat amount earned on reaching the tier, or <see langword="null"/>.</param>
    public RebateTier(Guid agreementId, decimal thresholdAmount, decimal ratePercent, decimal? flatAmount)
    {
        AgreementId = agreementId;
        ThresholdAmount = Math.Round(thresholdAmount, 2, MidpointRounding.AwayFromZero);
        RatePercent = Math.Round(ratePercent, 4, MidpointRounding.AwayFromZero);
        FlatAmount = flatAmount is { } flat ? Math.Round(flat, 2, MidpointRounding.AwayFromZero) : null;
    }

    /// <summary>Initializes a new instance of the <see cref="RebateTier"/> class for the persistence layer.</summary>
    private RebateTier()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the agreement.</summary>
    public Guid AgreementId { get; }

    /// <summary>Gets the cumulative volume from which the tier applies.</summary>
    public decimal ThresholdAmount { get; }

    /// <summary>Gets the rate in percent.</summary>
    public decimal RatePercent { get; }

    /// <summary>Gets the flat amount earned on reaching the tier.</summary>
    public decimal? FlatAmount { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}

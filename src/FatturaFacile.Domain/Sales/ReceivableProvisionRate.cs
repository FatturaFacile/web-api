// <copyright file="ReceivableProvisionRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The provision rate configured for an aging bucket (table "receivable_provision_rates"); a bucket without a row uses the
/// default rate of the calculator.
/// </summary>
/// <param name="bucketKey">The key of the aging bucket.</param>
/// <param name="ratePercent">The rate, from 0 to 100.</param>
public sealed class ReceivableProvisionRate(string bucketKey, decimal ratePercent) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the key of the aging bucket.
    /// </summary>
    public string BucketKey { get; } = bucketKey;

    /// <summary>
    /// Gets the rate in percent.
    /// </summary>
    public decimal RatePercent { get; private set; } = ratePercent;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the rate.
    /// </summary>
    /// <param name="ratePercent">The new rate.</param>
    public void ChangeRate(decimal ratePercent) => RatePercent = ratePercent;
}

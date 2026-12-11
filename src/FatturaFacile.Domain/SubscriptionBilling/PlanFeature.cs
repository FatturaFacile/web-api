// <copyright file="PlanFeature.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// A feature of a plan (table "sub_plan_features"): on or off, unlimited, or a metered quota with an included quantity and an
/// overage price.
/// </summary>
public sealed class PlanFeature : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest feature code.</summary>
    public const int CodeMaxLength = 50;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 150;

    /// <summary>
    /// Initializes a new instance of the <see cref="PlanFeature"/> class, active.
    /// </summary>
    /// <param name="planId">The plan.</param>
    /// <param name="featureCode">The code, unique in the plan.</param>
    /// <param name="name">The name.</param>
    /// <param name="metricType">The kind of feature, see <see cref="PlanFeatureMetricTypes"/>.</param>
    /// <param name="includedQuantity">The quantity included in the price.</param>
    /// <param name="overageUnitPrice">The price of a unit above the included quantity.</param>
    public PlanFeature(Guid planId, string featureCode, string name, string metricType, decimal includedQuantity, decimal overageUnitPrice)
    {
        PlanId = planId;
        FeatureCode = CatalogText.Required(featureCode, CodeMaxLength, nameof(featureCode));
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        MetricType = PlanFeatureMetricTypes.All.Contains(metricType, StringComparer.Ordinal) ? metricType : throw new ArgumentOutOfRangeException(nameof(metricType), metricType, "Unknown metric type.");
        IncludedQuantity = SubscriptionMoney.Round4(includedQuantity);
        OverageUnitPrice = SubscriptionMoney.Round4(overageUnitPrice);
        IsActive = true;
    }

    /// <summary>Initializes a new instance of the <see cref="PlanFeature"/> class for the persistence layer.</summary>
    private PlanFeature()
    {
        FeatureCode = string.Empty;
        Name = string.Empty;
        MetricType = PlanFeatureMetricTypes.MeteredQuota;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the plan.</summary>
    public Guid PlanId { get; }

    /// <summary>Gets the code.</summary>
    public string FeatureCode { get; }

    /// <summary>Gets the name.</summary>
    public string Name { get; }

    /// <summary>Gets the kind of feature.</summary>
    public string MetricType { get; }

    /// <summary>Gets the included quantity.</summary>
    public decimal IncludedQuantity { get; }

    /// <summary>Gets the price of a unit above the included quantity.</summary>
    public decimal OverageUnitPrice { get; }

    /// <summary>Gets a value indicating whether the feature is active.</summary>
    public bool IsActive { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

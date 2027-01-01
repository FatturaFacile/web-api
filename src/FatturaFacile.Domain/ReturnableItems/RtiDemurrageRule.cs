// <copyright file="RtiDemurrageRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>Free days and rates of a counterparty or of a whole tier.</summary>
public sealed class RtiDemurrageRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the container type id.</summary>
    public Guid? ContainerTypeId { get; set; }

    /// <summary>Gets or sets the counterparty type.</summary>
    public string CounterpartyType { get; set; } = RtiVocabulary.Customer;

    /// <summary>Gets or sets the counterparty id.</summary>
    public Guid? CounterpartyId { get; set; }

    /// <summary>Gets or sets the free days.</summary>
    public int FreeDays { get; set; }

    /// <summary>Gets or sets the daily demurrage rate.</summary>
    public decimal DailyDemurrageRate { get; set; }

    /// <summary>Gets or sets the grace period days.</summary>
    public int GracePeriodDays { get; set; }

    /// <summary>Gets or sets the buyout threshold days.</summary>
    public int? BuyoutThresholdDays { get; set; }

    /// <summary>Gets or sets the replacement unit price.</summary>
    public decimal? ReplacementUnitPrice { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the valid from.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the valid to.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets a value indicating whether the record is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

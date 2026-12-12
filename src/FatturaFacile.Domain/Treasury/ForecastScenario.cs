// <copyright file="ForecastScenario.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A liquidity forecast scenario: the delay of the collections, the acceleration of the payments and the growth factor applied to the
/// expected flows, table "forecast_scenarios" (Laravel "ForecastScenario").
/// </summary>
public sealed class ForecastScenario : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 50;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 150;

    /// <summary>The longest description.</summary>
    public const int DescriptionMaxLength = 2000;

    /// <summary>The code of the implicit scenario that changes nothing.</summary>
    public const string BaselineCode = "BASELINE";

    /// <summary>The name of the implicit scenario that changes nothing.</summary>
    public const string BaselineName = "Baseline";

    /// <summary>
    /// Initializes a new instance of the <see cref="ForecastScenario"/> class, active and without assumptions.
    /// </summary>
    /// <param name="code">The code, unique in the tenant.</param>
    /// <param name="name">The name.</param>
    public ForecastScenario(string code, string name)
    {
        Code = CatalogText.Required(code, CodeMaxLength, nameof(code));
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        SalesGrowthFactor = 1m;
        IsActive = true;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ForecastScenario"/> class for the persistence layer.
    /// </summary>
    private ForecastScenario()
    {
        Code = string.Empty;
        Name = string.Empty;
        SalesGrowthFactor = 1m;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the description, if any.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the scenario is the baseline of the tenant.
    /// </summary>
    public bool IsBaseline { get; private set; }

    /// <summary>
    /// Gets the days the collections are delayed by.
    /// </summary>
    public int CollectionDelayDays { get; private set; }

    /// <summary>
    /// Gets the days the payments are brought forward by.
    /// </summary>
    public int DisbursementAccelerationDays { get; private set; }

    /// <summary>
    /// Gets the factor the expected inflows are multiplied by.
    /// </summary>
    public decimal SalesGrowthFactor { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the scenario is in use.
    /// </summary>
    public bool IsActive { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the description.
    /// </summary>
    /// <param name="description">The description, if any.</param>
    public void Describe(string? description) => Description = CatalogText.Optional(description, DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Sets the assumptions applied to the expected flows.
    /// </summary>
    /// <param name="collectionDelayDays">The days the collections are delayed by.</param>
    /// <param name="disbursementAccelerationDays">The days the payments are brought forward by.</param>
    /// <param name="salesGrowthFactor">The factor the expected inflows are multiplied by.</param>
    public void SetAssumptions(int collectionDelayDays, int disbursementAccelerationDays, decimal salesGrowthFactor)
    {
        CollectionDelayDays = collectionDelayDays;
        DisbursementAccelerationDays = disbursementAccelerationDays;
        SalesGrowthFactor = salesGrowthFactor;
    }

    /// <summary>
    /// Marks the scenario as the baseline of the tenant.
    /// </summary>
    public void MarkBaseline() => IsBaseline = true;
}

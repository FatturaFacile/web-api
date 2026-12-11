// <copyright file="InflationIndex.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The value of an inflation index for a month (table "sub_inflation_indices"), which the indexation of the subscriptions reads.
/// There is one value per type and month.
/// </summary>
public sealed class InflationIndex : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest base period.</summary>
    public const int BasePeriodMaxLength = 30;

    /// <summary>The longest source.</summary>
    public const int SourceMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="InflationIndex"/> class.
    /// </summary>
    /// <param name="indexType">The index, see <see cref="InflationIndexTypes"/>.</param>
    /// <param name="referenceMonth">Any day of the month; the first day is kept.</param>
    /// <param name="indexValue">The value, above zero.</param>
    public InflationIndex(string indexType, DateOnly referenceMonth, decimal indexValue)
    {
        IndexType = InflationIndexTypes.All.Contains(indexType, StringComparer.Ordinal) ? indexType : throw new ArgumentOutOfRangeException(nameof(indexType), indexType, "Unsupported index type.");
        ReferenceMonth = new DateOnly(referenceMonth.Year, referenceMonth.Month, 1);
        IndexValue = indexValue > 0m ? SubscriptionMoney.Round4(indexValue) : throw new ArgumentOutOfRangeException(nameof(indexValue), indexValue, "The index value must be positive.");
    }

    /// <summary>Initializes a new instance of the <see cref="InflationIndex"/> class for the persistence layer.</summary>
    private InflationIndex()
    {
        IndexType = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the index.</summary>
    public string IndexType { get; }

    /// <summary>Gets the first day of the month the value belongs to.</summary>
    public DateOnly ReferenceMonth { get; }

    /// <summary>Gets the value.</summary>
    public decimal IndexValue { get; private set; }

    /// <summary>Gets the base period of the series (for example "2015=100").</summary>
    public string? BasePeriod { get; private set; }

    /// <summary>Gets where the value comes from.</summary>
    public string? Source { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Replaces the value, the base period and the source of the month.</summary>
    /// <param name="indexValue">The value, above zero.</param>
    /// <param name="basePeriod">The base period.</param>
    /// <param name="source">The source.</param>
    /// <exception cref="ArgumentOutOfRangeException">The value is not above zero.</exception>
    public void Record(decimal indexValue, string? basePeriod, string? source)
    {
        IndexValue = indexValue > 0m ? SubscriptionMoney.Round4(indexValue) : throw new ArgumentOutOfRangeException(nameof(indexValue), indexValue, "The index value must be positive.");
        BasePeriod = CatalogText.Optional(basePeriod, BasePeriodMaxLength, nameof(basePeriod));
        Source = CatalogText.Optional(source, SourceMaxLength, nameof(source));
    }
}

// <copyright file="PriceIndexRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// The published value of a price index for one month (table "price_index_rates"), entered by the company.
/// </summary>
/// <param name="indexType">The index, see <see cref="PriceIndexTypes"/>.</param>
/// <param name="period">The month ("yyyy-MM").</param>
/// <param name="indexValue">The index value.</param>
public sealed class PriceIndexRate(string indexType, string period, decimal indexValue) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest source reference.</summary>
    public const int SourceReferenceMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the index.</summary>
    public string IndexType { get; } = CatalogText.Required(indexType, 32, nameof(indexType));

    /// <summary>Gets the month.</summary>
    public string Period { get; } = CatalogText.Required(period, 7, nameof(period));

    /// <summary>Gets the index value.</summary>
    public decimal IndexValue { get; private set; } = indexValue;

    /// <summary>Gets the day the value was published.</summary>
    public DateOnly? PublishedAt { get; private set; }

    /// <summary>Gets where the value comes from.</summary>
    public string? SourceReference { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Replaces the value and its provenance.</summary>
    /// <param name="value">The index value.</param>
    /// <param name="publishedAt">The publication day, or null.</param>
    /// <param name="sourceReference">The source, or null.</param>
    public void Revise(decimal value, DateOnly? publishedAt, string? sourceReference)
    {
        IndexValue = value;
        PublishedAt = publishedAt;
        SourceReference = CatalogText.Optional(sourceReference, SourceReferenceMaxLength, nameof(sourceReference));
    }
}

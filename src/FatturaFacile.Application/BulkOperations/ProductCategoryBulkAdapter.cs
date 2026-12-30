// <copyright file="ProductCategoryBulkAdapter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Product categories.</summary>
/// <param name="repository">The categories.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
public sealed class ProductCategoryBulkAdapter(IRepository<ProductCategory> repository, IQueryExecutor executor, ITenantProvider tenant)
    : BulkRecordAdapter<ProductCategory>(repository, executor, tenant)
{
    /// <inheritdoc/>
    public override IReadOnlyList<string> Entities { get; } = ["product_categories"];

    /// <inheritdoc/>
    public override IReadOnlyList<string> ReferenceSuffixes { get; } = ["CategoryId", "ParentId"];

    /// <inheritdoc/>
    protected override string? Label(ProductCategory record) => record?.Name;

    /// <inheritdoc/>
    protected override Dictionary<string, string?> Read(ProductCategory record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new(StringComparer.Ordinal) { ["name"] = record.Name, ["parent_id"] = record.ParentId?.ToString("D") };
    }

    /// <inheritdoc/>
    protected override Task<ProductCategory> NewAsync(string entity, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken) =>
        Task.FromResult(new ProductCategory(Text(values, "name")!));

    /// <inheritdoc/>
    protected override Task ApplyAsync(ProductCategory record, IReadOnlyDictionary<string, string?> values, IReadOnlySet<string> changed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return ApplyCoreAsync(record, values, changed, cancellationToken);
    }

    private async Task ApplyCoreAsync(ProductCategory record, IReadOnlyDictionary<string, string?> values, IReadOnlySet<string> changed, CancellationToken cancellationToken)
    {
        if (Touches(changed, "name"))
        {
            record.Rename(Text(values, "name")!);
        }

        if (Touches(changed, "parent_id"))
        {
            var parentId = Id(values, "parent_id");
            var all = await Executor.ToListAsync(Repository.Query().OrderBy(c => c.Id), cancellationToken).ConfigureAwait(false);
            BulkHierarchy.Ensure(record.Id, parentId, all.ToDictionary(c => c.Id, c => c.ParentId));
            record.MoveUnder(parentId);
        }
    }
}

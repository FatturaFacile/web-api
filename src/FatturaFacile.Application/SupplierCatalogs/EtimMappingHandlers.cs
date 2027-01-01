// <copyright file="EtimMappingHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierCatalogs;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The ETIM to product category mappings.</summary>
/// <param name="mappings">The mappings.</param>
/// <param name="categories">The product categories.</param>
/// <param name="items">The articles.</param>
/// <param name="products">The products.</param>
/// <param name="paging">Paging.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EtimMappingHandlers(
    IRepository<EtimCategoryMapping> mappings,
    IRepository<ProductCategory> categories,
    IRepository<ExternalCatalogItem> items,
    IRepository<CatalogProduct> products,
    CatalogPaging paging,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListEtimMappingsQuery, GridPagedResult<EtimMappingDto>>,
    IRequestHandler<SaveEtimMappingCommand, EtimMappingDto>,
    IRequestHandler<DeleteEtimMappingCommand, bool>,
    IRequestHandler<ApplyEtimMappingsCommand, int>
{
    /// <inheritdoc/>
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Performance", "CA1862:Use the StringComparison method overloads", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    public Task<GridPagedResult<EtimMappingDto>> Handle(ListEtimMappingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = mappings.Query();
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            query = query.Where(m => m.EtimClassCode.ToLower().Contains(term));
        }

        return paging.PageAsync<EtimCategoryMapping, EtimMappingDto>(
            query.OrderBy(m => m.EtimClassCode).ThenBy(m => m.Id),
            request.Page,
            request.PerPage,
            async rows =>
            {
                var ids = rows.Select(r => r.ProductCategoryId).Distinct().ToList();
                var names = (await categories.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.Name);
                return [.. rows.Select(r => Map(r, names.GetValueOrDefault(r.ProductCategoryId)))];
            },
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<EtimMappingDto> Handle(SaveEtimMappingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SaveAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(DeleteEtimMappingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DeleteAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<int> Handle(ApplyEtimMappingsCommand request, CancellationToken cancellationToken) => ApplyAsync(cancellationToken);

    private static EtimMappingDto Map(EtimCategoryMapping m, string? category) =>
        new(m.Id, m.EtimClassCode, m.EtimVersion, m.ProductCategoryId, category, m.IsActive, m.CreatedAt);

    private async Task<EtimCategoryMapping> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await mappings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CatalogErrors.Missing("etim_mapping");

    private async Task<EtimMappingDto> SaveAsync(SaveEtimMappingCommand command, CancellationToken cancellationToken)
    {
        var input = command.Input;
        var mapping = command.Id is { } id ? await RequireAsync(id, cancellationToken).ConfigureAwait(false) : new EtimCategoryMapping();
        var code = input.EtimClassCode?.Trim().ToUpperInvariant() ?? mapping.EtimClassCode;
        var mappingId = mapping.Id;
        if (await mappings.AnyAsync(m => m.EtimClassCode == code && m.Id != mappingId, cancellationToken).ConfigureAwait(false))
        {
            throw CatalogErrors.Invalid("etim_class_taken", "etim_class_code", "The ETIM class is already mapped.");
        }

        var categoryId = input.ProductCategoryId ?? mapping.ProductCategoryId;
        var category = await categories.GetByIdAsync(categoryId, cancellationToken).ConfigureAwait(false)
            ?? throw CatalogErrors.Invalid("category_invalid", "product_category_id", "The selected product category id is invalid.");
        mapping.EtimClassCode = code;
        mapping.EtimVersion = input.EtimVersion ?? mapping.EtimVersion;
        mapping.ProductCategoryId = categoryId;
        mapping.IsActive = input.IsActive ?? mapping.IsActive;
        if (command.Id is null)
        {
            await mappings.AddAsync(mapping, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            mappings.Update(mapping);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Map(mapping, category.Name);
    }

    private async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        mappings.Remove(await RequireAsync(id, cancellationToken).ConfigureAwait(false));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    private async Task<int> ApplyAsync(CancellationToken cancellationToken)
    {
        var map = (await mappings.ListAsync(m => m.IsActive, cancellationToken).ConfigureAwait(false))
            .GroupBy(m => m.EtimClassCode, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().ProductCategoryId, StringComparer.Ordinal);
        var promoted = await items.ListAsync(i => i.PromotedProductId != null && i.EtimClassCode != null, cancellationToken).ConfigureAwait(false);
        var ids = promoted.Select(i => i.PromotedProductId!.Value).Distinct().ToList();
        var open = (await products.ListAsync(p => ids.Contains(p.Id) && p.CategoryId == null, cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var updated = 0;
        foreach (var item in promoted)
        {
            if (map.TryGetValue(item.EtimClassCode!, out var category) && open.Remove(item.PromotedProductId!.Value, out var product))
            {
                product.Classify(category, product.BrandId, product.UnitOfMeasureId);
                products.Update(product);
                updated++;
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return updated;
    }
}

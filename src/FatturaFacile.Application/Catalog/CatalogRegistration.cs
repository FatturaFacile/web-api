// <copyright file="CatalogRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.Brands;
using FatturaFacile.Application.Catalog.Categories;
using FatturaFacile.Application.Catalog.Common;
using FatturaFacile.Application.Catalog.CustomsTaric;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Catalog.TradeAgreements;
using FatturaFacile.Application.Catalog.Units;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Catalog;

/// <summary>
/// Registers the catalog services. The generic handlers of the resources without child rows are closed explicitly
/// because the assembly scan does not close open generic handlers.
/// </summary>
public static class CatalogRegistration
{
    /// <summary>
    /// Registers the catalog handlers and helpers.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddCatalog(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<PriceListLoopGuard>();
        _ = services.AddScoped<IContactPricingLookup, ContactPricingLookup>();

        _ = services.AddLookup<ProductBrand, ProductBrandDto>();
        _ = services.AddLookup<ProductCategory, ProductCategoryDto>();
        _ = services.AddLookup<UnitOfMeasure, UnitOfMeasureDto>();
        _ = services.AddSingleRow<CustomsTaricCode, CustomsTaricCodeDto>();
        return services.AddSingleRow<FreeTradeAgreement, FreeTradeAgreementDto>();
    }

    private static IServiceCollection AddLookup<TEntity, TDto>(this IServiceCollection services)
        where TEntity : class, IEntity =>
        services
            .AddSingleRow<TEntity, TDto>()
            .AddTransient<IRequestHandler<ListCatalogItemsQuery<TEntity, TDto>, IReadOnlyList<TDto>>, ListCatalogItemsQueryHandler<TEntity, TDto>>();

    private static IServiceCollection AddSingleRow<TEntity, TDto>(this IServiceCollection services)
        where TEntity : class, IEntity =>
        services
            .AddTransient<IRequestHandler<GetCatalogItemQuery<TEntity, TDto>, TDto>, GetCatalogItemQueryHandler<TEntity, TDto>>()
            .AddTransient<IRequestHandler<DeleteCatalogItemCommand<TEntity>, bool>, DeleteCatalogItemCommandHandler<TEntity>>();
}

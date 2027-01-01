// <copyright file="SupplierCatalogsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Dependency injection of the supplier catalog services.</summary>
public static class SupplierCatalogsRegistration
{
    /// <summary>Runs the add supplier catalogs operation.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The result of the add supplier catalogs operation.</returns>
    public static IServiceCollection AddSupplierCatalogs(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<CatalogPaging>();
        _ = services.AddScoped<CatalogSuppliers>();
        _ = services.AddScoped<CatalogImportRepositories>();
        _ = services.AddScoped<CatalogImporter>();
        _ = services.AddScoped<CatalogItemSearch>();
        _ = services.AddScoped<CatalogPromoter>();
        _ = services.AddScoped<ComparisonRepositories>();
        _ = services.AddScoped<ComparisonMaterials>();
        _ = services.AddScoped<ComparisonOfferFinder>();
        _ = services.AddScoped<OriginDutyResolver>();
        return services;
    }
}

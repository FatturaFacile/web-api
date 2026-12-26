// <copyright file="BulkOperationsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Registers the services of the bulk operations.</summary>
public static class BulkOperationsRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddBulkOperations(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services
            .AddScoped<BulkTexts>()
            .AddScoped<BulkOperationReader>()
            .AddScoped<BulkImportSource>()
            .AddScoped<BulkQualityRules>()
            .AddScoped<BulkRecordSelector>()
            .AddScoped<BulkUpdatePlanner>()
            .AddScoped<BulkScopeGuard>()
            .AddScoped<IBulkExportSource, EmployeeBulkSource>()
            .AddScoped<IBulkExportSource, AssetBulkSource>()
            .AddScoped<IBulkExportSource, InvoiceBulkSource>()
            .AddScoped<IBulkExportSource, JournalEntryBulkSource>()
            .AddScoped<BulkImportPipeline>()
            .AddScoped<BulkImportRunner>()
            .AddScoped<BulkRecordAdapters>()
            .AddScoped<IBulkRecordAdapter, ContactBulkAdapter>()
            .AddScoped<IBulkRecordAdapter, ProductBulkAdapter>()
            .AddScoped<IBulkRecordAdapter, ProductCategoryBulkAdapter>()
            .AddScoped<IBulkRecordAdapter, LedgerAccountBulkAdapter>()
            .AddScoped<IBulkRecordAdapter, VatCodeBulkAdapter>()
            .AddScoped<IBulkRecordAdapter, PaymentTermBulkAdapter>()
            .AddScoped<IBulkRecordAdapter, WarehouseBulkAdapter>();
        return services;
    }
}

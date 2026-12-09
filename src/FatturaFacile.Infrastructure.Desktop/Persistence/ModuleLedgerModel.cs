// <copyright file="ModuleLedgerModel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Settings;
using FatturaFacile.Infrastructure.Persistence.Configurations;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence;

/// <summary>
/// Maps the module ledger (the chart of accounts, the fiscal calendar, the journal, the subledgers, the posting accounts and the
/// exchange rates) on the offline desktop database. The mappings are the ones of the cross-platform infrastructure
/// (ApplicationDbContext), so the desktop reads and writes the same tables the web application does; only what the desktop does
/// not carry is cut off: the platform tenant table (the desktop keeps its tenants in its own legacy table, see
/// <see cref="Accounting.DesktopTenantRepository"/>) and the cost center and profit center tables of the module (their identifiers stay on the
/// journal lines as plain columns).
/// </summary>
public static class ModuleLedgerModel
{
    private static readonly Type[] CutOffTypes = [typeof(Tenant), typeof(CostCenter), typeof(ProfitCenter)];

    /// <summary>
    /// Gets the entity types of the module ledger the desktop maps.
    /// </summary>
    public static IReadOnlyList<Type> EntityTypes { get; } =
    [
        typeof(LedgerAccount),
        typeof(FiscalYear),
        typeof(FiscalPeriod),
        typeof(PeriodLock),
        typeof(JournalEntry),
        typeof(JournalLine),
        typeof(JournalNumberSequence),
        typeof(CustomerSubledgerItem),
        typeof(SupplierSubledgerItem),
        typeof(DefaultPostingAccount),
        typeof(LedgerSetting),
        typeof(ExchangeRate),
    ];

    /// <summary>
    /// Maps the module ledger: the table mappings, the snake case columns, the UTC date conversion and the tenant, company and
    /// soft delete query filters.
    /// </summary>
    /// <param name="modelBuilder">The model builder.</param>
    /// <param name="scope">The database context the query filters read the active tenant and company scope from (it must expose
    /// the CurrentTenantId, IsCompanyScoped and CompanyScopeIds properties).</param>
    public static void Configure(ModelBuilder modelBuilder, DbContext scope)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        ArgumentNullException.ThrowIfNull(scope);

        _ = modelBuilder.ApplyConfiguration(new TenantConfiguration());
        _ = modelBuilder.ApplyConfiguration(new LedgerAccountConfiguration());
        _ = modelBuilder.ApplyConfiguration(new FiscalYearConfiguration());
        _ = modelBuilder.ApplyConfiguration(new FiscalPeriodConfiguration());
        _ = modelBuilder.ApplyConfiguration(new PeriodLockConfiguration());
        _ = modelBuilder.ApplyConfiguration(new JournalEntryConfiguration());
        _ = modelBuilder.ApplyConfiguration(new JournalLineConfiguration());
        _ = modelBuilder.ApplyConfiguration(new JournalNumberSequenceConfiguration());
        _ = modelBuilder.ApplyConfiguration(new CustomerSubledgerItemConfiguration());
        _ = modelBuilder.ApplyConfiguration(new SupplierSubledgerItemConfiguration());
        _ = modelBuilder.ApplyConfiguration(new DefaultPostingAccountConfiguration());
        _ = modelBuilder.ApplyConfiguration(new LedgerSettingConfiguration());
        _ = modelBuilder.ApplyConfiguration(new ExchangeRateConfiguration());

        CutOff(modelBuilder);

        foreach (var clrType in EntityTypes)
        {
            ConfigureColumns(modelBuilder, clrType);
            ApplyFilters(modelBuilder, clrType, scope);
        }
    }

    private static void CutOff(ModelBuilder modelBuilder)
    {
        var model = modelBuilder.Model;
        foreach (var entityType in model.GetEntityTypes().ToList())
        {
            foreach (var foreignKey in entityType.GetForeignKeys().Where(f => CutOffTypes.Contains(f.PrincipalEntityType.ClrType)).ToList())
            {
                _ = entityType.RemoveForeignKey(foreignKey);
            }
        }

        foreach (var clrType in CutOffTypes)
        {
            if (model.FindEntityType(clrType) is { } cut)
            {
                _ = model.RemoveEntityType(cut);
            }
        }
    }

    private static void ConfigureColumns(ModelBuilder modelBuilder, Type clrType)
    {
        var entityType = modelBuilder.Model.FindEntityType(clrType)!;
        foreach (var property in entityType.GetProperties())
        {
            var column = property.GetColumnName();
            if (string.Equals(column, property.Name, StringComparison.Ordinal))
            {
                property.SetColumnName(NamingConventions.ToSnakeCase(property.Name));
            }

            if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
            {
                property.SetValueConverter(new UtcDateTimeConverter());
            }
        }
    }

    private static void ApplyFilters(ModelBuilder modelBuilder, Type clrType, DbContext scope)
    {
        var builder = modelBuilder.Entity(clrType);
        var context = Expression.Constant(scope);

        if (typeof(ITenantEntity).IsAssignableFrom(clrType))
        {
            _ = builder.HasQueryFilter(QueryFilterNames.Tenant, QueryFilterBuilder.BuildTenantFilter(clrType, context));
        }

        if (typeof(ICompanyEntity).IsAssignableFrom(clrType))
        {
            _ = builder.HasQueryFilter(QueryFilterNames.Company, QueryFilterBuilder.BuildCompanyFilter(clrType, context));
        }

        if (typeof(ISoftDeletable).IsAssignableFrom(clrType))
        {
            _ = builder.HasQueryFilter(QueryFilterNames.SoftDelete, QueryFilterBuilder.BuildSoftDeleteFilter(clrType));
        }
    }
}

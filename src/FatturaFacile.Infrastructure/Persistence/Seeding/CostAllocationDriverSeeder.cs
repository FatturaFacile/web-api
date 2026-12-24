// <copyright file="CostAllocationDriverSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.IndustrialCosting;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The default allocation drivers of the industrial cost accounting (Laravel "IndustrialCostDriverSeeder"), as global read-only rows.
/// The label of each driver is the "ica.driverName.&lt;code&gt;" text of the dictionary. Only a missing code is added; a row that
/// exists, deleted or not, is left as it is.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class CostAllocationDriverSeeder(ApplicationDbContext context) : IDataSeeder
{
    private const string Mes = "MES_MOD061";
    private const string Wms = "WMS_MOD051";
    private const string Payroll = "PAYROLL_MOD075";
    private const string Fixed = "FIXED";
    private const string Variable = "VARIABLE";

    private static readonly (string Code, string Name, string Unit, string Source, string Type)[] Definitions =
    [
        ("sqm", "Floor area", "sqm", DriverSources.Manual, Fixed),
        ("kwh", "Energy consumption", "kWh", DriverSources.Manual, Variable),
        ("machine_hours", "Machine hours", "h", Mes, Variable),
        ("man_hours", "Man hours", "h", Payroll, Variable),
        ("setup_count", "Set-ups", "n", Mes, Variable),
        ("quality_checks", "Quality checks", "n", Mes, Variable),
        ("order_lines", "Order lines", "n", Wms, Variable),
        ("pallet_moves", "Pallet moves", "n", Wms, Variable),
        ("headcount", "Headcount", "n", Payroll, DriverTypes.Statistical),
    ];

    /// <inheritdoc/>
    public int Order => 94;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<CostAllocationDriver>()
            .IgnoreQueryFilters()
            .Where(d => d.TenantId == null)
            .Select(d => d.Code)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var (code, name, unit, source, type) in Definitions)
        {
            if (existing.Contains(code, StringComparer.Ordinal))
            {
                continue;
            }

            _ = context.Set<CostAllocationDriver>().Add(new CostAllocationDriver
            {
                Code = code,
                Name = name,
                UnitOfMeasure = unit,
                SourceModule = source,
                DriverType = type,
            });
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}

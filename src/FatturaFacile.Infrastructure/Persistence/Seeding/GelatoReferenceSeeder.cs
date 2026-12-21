// <copyright file="GelatoReferenceSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato;
using FatturaFacile.Domain.ArtisanalGelato;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Global catalog of technical ingredients for the artisanal gelato, sorbet and chocolaterie vertical
/// (Laravel "GelatoReferenceSeeder"), idempotent and keyed by <see cref="GelatoTechnicalIngredient.Code"/>.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class GelatoReferenceSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 85;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<GelatoTechnicalIngredient>()
            .IgnoreQueryFilters()
            .Where(i => i.TenantId == null && i.DeletedAt == null)
            .ToDictionaryAsync(i => i.Code, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);

        foreach (var row in GelatoReferenceData.Rows())
        {
            if (!existing.TryGetValue(row.Code, out var entity))
            {
                entity = new GelatoTechnicalIngredient { Code = row.Code };
                entity.AssignTenant(tenantId: null);
                _ = context.Set<GelatoTechnicalIngredient>().Add(entity);
                existing[row.Code] = entity;
            }

            entity.NameJson = ArtisanalGelatoJson.Serialize(new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["it"] = row.It,
                ["en"] = row.En,
                ["de"] = row.De,
                ["fr"] = row.Fr,
            });
            entity.Category = row.Category;
            entity.Pod = row.Pod;
            entity.Pac = row.Pac;
            entity.MilkFatPercent = row.MilkFatPercent;
            entity.OtherFatPercent = row.OtherFatPercent;
            entity.SlngPercent = row.SlngPercent;
            entity.TotalSolidsPercent = row.TotalSolidsPercent;
            entity.WaterPercent = Math.Max(0m, 100m - row.TotalSolidsPercent);
            entity.SugarPercent = row.SugarPercent;
            entity.SoluteClass = row.SoluteClass;
            entity.FiberPercent = row.FiberPercent;
            entity.ProteinPercent = row.ProteinPercent;
            entity.KcalPer100g = row.KcalPer100g;
            entity.CostPerKg = row.CostPerKg;
            entity.Brix = row.Brix;
            entity.CocoaButterPercent = row.CocoaButterPercent;
            entity.CocoaMassPercent = row.CocoaMassPercent;
            entity.AllergensJson = ArtisanalGelatoJson.Serialize(row.Allergens);
            entity.IsVegan = row.IsVegan;
            entity.IsDefrosted = row.IsDefrosted;
            entity.IsActive = true;
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}

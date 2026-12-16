// <copyright file="AbcProductCostCalculationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AbcProductCostCalculation"/> to the Laravel table "abc_product_cost_calculations".</summary>
public sealed class AbcProductCostCalculationConfiguration : IEntityTypeConfiguration<AbcProductCostCalculation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AbcProductCostCalculation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("abc_product_cost_calculations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LotNumber).HasMaxLength(60);
        _ = builder.Property(e => e.ProductFamily).HasMaxLength(80);
        _ = builder.Property(e => e.ValuationStrategy).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.BatchQuantity).HasPrecision(18, 6);
        _ = builder.Property(e => e.DirectMaterialCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.DirectLaborCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.DirectMachineCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalIndustrialCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.CommercialAdminOverheadCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.FullCommercialCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitIndustrialCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.UnitFullCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.TraditionalUnitCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.SellingPrice).HasPrecision(18, 6);
        _ = builder.Property(e => e.ContributionMargin1).HasPrecision(18, 4);
        _ = builder.Property(e => e.ContributionMargin2).HasPrecision(18, 4);
        _ = builder.Property(e => e.ContributionMargin3).HasPrecision(18, 4);
        _ = builder.Property(e => e.RunId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.ProductionOrderId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.IsLowVolumeMarginErosion);
        _ = builder.Property(e => e.IndirectActivitiesJson).HasColumnName("abc_indirect_activities_json");
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductFamily });
        _ = builder.HasIndex(e => e.RunId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

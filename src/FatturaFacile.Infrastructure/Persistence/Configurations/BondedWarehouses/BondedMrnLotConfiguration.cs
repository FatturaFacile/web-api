// <copyright file="BondedMrnLotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.BondedWarehouses;

/// <summary>
/// Mapping of <see cref="BondedMrnLot"/>.
/// </summary>
public sealed class BondedMrnLotConfiguration : IEntityTypeConfiguration<BondedMrnLot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BondedMrnLot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_bonded_mrn_lots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MrnNumber).HasMaxLength(18).IsRequired();
        _ = builder.Property(e => e.DeclarationType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TaricHsCode).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.CountryOfOrigin).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.PreferentialAgreementCode).HasMaxLength(30);
        _ = builder.Property(e => e.UnitOfMeasure).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.InitialQuantity).HasPrecision(16, 4);
        _ = builder.Property(e => e.RemainingQuantity).HasPrecision(16, 4);
        _ = builder.Property(e => e.InitialNetWeightKg).HasPrecision(16, 3);
        _ = builder.Property(e => e.RemainingNetWeightKg).HasPrecision(16, 3);
        _ = builder.Property(e => e.InitialGrossWeightKg).HasPrecision(16, 3);
        _ = builder.Property(e => e.RemainingGrossWeightKg).HasPrecision(16, 3);
        _ = builder.Property(e => e.CustomsStatisticalValue).HasPrecision(16, 2);
        _ = builder.Property(e => e.DutyRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.VatRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.SuspendedDutyAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.SuspendedVatAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.CguEngagedAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.CustomsStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Revision).IsConcurrencyToken();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CustomsWarehouseAuthorization>().WithMany().HasForeignKey(e => e.AuthorizationId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<CatalogProduct>().WithMany().HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.MrnNumber, e.MrnItemNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.AuthorizationId, e.ProductId, e.EntryDate });
    }
}

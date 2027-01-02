// <copyright file="SupplierAsnUnitConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>
/// Maps <see cref="SupplierAsnUnit"/>.
/// </summary>
public sealed class SupplierAsnUnitConfiguration : IEntityTypeConfiguration<SupplierAsnUnit>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SupplierAsnUnit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_asn_logistic_units");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AsnId);
        _ = builder.Property(e => e.Sscc).HasMaxLength(18).IsRequired();
        _ = builder.Property(e => e.UnitType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.GrossWeightKg).HasPrecision(18, 3);

        // A code identifies one live unit of the company; released units keep their row.
        _ = builder.HasIndex(e => new { e.TenantId, e.Sscc }).IsUnique().HasFilter("deleted_at IS NULL").HasDatabaseName("ux_sp_asn_logistic_units_sscc");
        _ = builder.HasIndex(e => new { e.TenantId, e.AsnId });
        _ = builder.HasOne<SupplierAsn>().WithMany().HasForeignKey(e => e.AsnId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

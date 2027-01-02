// <copyright file="SupplierAsnUnitLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>
/// Maps <see cref="SupplierAsnUnitLine"/>.
/// </summary>
public sealed class SupplierAsnUnitLineConfiguration : IEntityTypeConfiguration<SupplierAsnUnitLine>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SupplierAsnUnitLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_asn_logistic_unit_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AsnId);
        _ = builder.Property(e => e.LogisticUnitId);
        _ = builder.Property(e => e.AsnLineId);
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.AsnId });
        _ = builder.HasIndex(e => new { e.TenantId, e.LogisticUnitId });
        _ = builder.HasOne<SupplierAsnUnit>().WithMany().HasForeignKey(e => e.LogisticUnitId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SupplierAsnLine>().WithMany().HasForeignKey(e => e.AsnLineId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

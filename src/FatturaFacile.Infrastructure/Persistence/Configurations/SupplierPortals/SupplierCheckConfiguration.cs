// <copyright file="SupplierCheckConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierCheck"/> to "sp_supplier_checks".</summary>
public sealed class SupplierCheckConfiguration : IEntityTypeConfiguration<SupplierCheck>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierCheck> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_supplier_checks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.CheckType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Result).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.CheckedAt);
        _ = builder.Property(e => e.ValidUntil);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.CheckedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

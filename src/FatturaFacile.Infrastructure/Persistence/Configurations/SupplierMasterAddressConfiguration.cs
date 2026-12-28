// <copyright file="SupplierMasterAddressConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierMaster;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SupplierMasterAddress"/> to "supplier_master_addresses".</summary>
public sealed class SupplierMasterAddressConfiguration : IEntityTypeConfiguration<SupplierMasterAddress>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierMasterAddress> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_master_addresses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AddressType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Street).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.PostalCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.City).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.Province).HasMaxLength(60);
        _ = builder.Property(e => e.CountryCode).HasMaxLength(2).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Supplier>().WithMany().HasForeignKey(e => e.SupplierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
    }
}

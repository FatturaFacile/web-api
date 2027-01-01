// <copyright file="SupplierMasterContactConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierMaster;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SupplierMasterContact"/> to "supplier_master_contacts".</summary>
public sealed class SupplierMasterContactConfiguration : IEntityTypeConfiguration<SupplierMasterContact>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierMasterContact> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_master_contacts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Email).HasMaxLength(255);
        _ = builder.Property(e => e.Phone).HasMaxLength(50);
        _ = builder.Property(e => e.JobTitle).HasMaxLength(100);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Supplier>().WithMany().HasForeignKey(e => e.SupplierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
    }
}

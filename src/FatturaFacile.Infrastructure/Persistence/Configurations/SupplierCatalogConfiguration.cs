// <copyright file="SupplierCatalogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of the supplier catalogue entries.
/// </summary>
public sealed class SupplierCatalogConfiguration : IEntityTypeConfiguration<SupplierCatalog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierCatalog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_catalogs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.CompanyId);
        _ = builder.Property(c => c.SupplierId).IsRequired();
        _ = builder.Property(c => c.SupplierPartNumber).HasMaxLength(SupplierCatalog.CodeMaxLength).IsRequired();
        _ = builder.Property(c => c.InternalSku).HasMaxLength(SupplierCatalog.CodeMaxLength);
        _ = builder.Property(c => c.Name).HasMaxLength(SupplierCatalog.NameMaxLength).IsRequired();
        _ = builder.Property(c => c.Description);
        _ = builder.Property(c => c.Uom).HasMaxLength(SupplierCatalog.UomMaxLength).IsRequired();
        _ = builder.Property(c => c.LeadTimeDays);
        _ = builder.Property(c => c.MinimumOrderQuantity).HasPrecision(18, 4);
        _ = builder.Property(c => c.IsActive);
        _ = builder.Property(c => c.ItemCategory).HasMaxLength(SupplierCatalog.NameMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(c => c.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Supplier>().WithMany().HasForeignKey(c => c.SupplierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.SupplierId, c.SupplierPartNumber });
        _ = builder.HasIndex(c => c.InternalSku);
        _ = builder.HasIndex(c => c.CompanyId);
    }
}

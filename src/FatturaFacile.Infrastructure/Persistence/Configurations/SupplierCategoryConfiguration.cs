// <copyright file="SupplierCategoryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SupplierCategory"/> to "supplier_categories".
/// </summary>
public sealed class SupplierCategoryConfiguration : IEntityTypeConfiguration<SupplierCategory>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierCategory> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_categories");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.CompanyId);
        _ = builder.Property(c => c.Code).HasMaxLength(SupplierCategory.TextMaxLength).IsRequired();
        _ = builder.Property(c => c.Name).HasMaxLength(SupplierCategory.TextMaxLength).IsRequired();
        _ = builder.Property(c => c.Description);
        _ = builder.Property(c => c.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(c => c.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(c => new { c.TenantId, c.Code });
    }
}

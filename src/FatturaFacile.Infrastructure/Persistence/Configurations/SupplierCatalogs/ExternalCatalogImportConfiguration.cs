// <copyright file="ExternalCatalogImportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierCatalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierCatalogs;

/// <summary>
/// Mapping of <see cref="ExternalCatalogImport"/>.
/// </summary>
public sealed class ExternalCatalogImportConfiguration : IEntityTypeConfiguration<ExternalCatalogImport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExternalCatalogImport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sc_imports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Format).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DetectedFormat).HasMaxLength(30);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Charset).HasMaxLength(20);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.DiffThreshold).HasPrecision(9, 3);
        _ = builder.Property(e => e.ErrorSummary).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

// <copyright file="SafetyDataSheetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SafetyDataSheet"/> to "safety_data_sheets".
/// </summary>
public sealed class SafetyDataSheetConfiguration : IEntityTypeConfiguration<SafetyDataSheet>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SafetyDataSheet> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("safety_data_sheets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.ProductId).IsRequired();
        _ = builder.Property(s => s.Language).HasMaxLength(SafetyDataSheet.LanguageMaxLength).IsRequired();
        _ = builder.Property(s => s.Title).HasMaxLength(SafetyDataSheet.TitleMaxLength).IsRequired();
        _ = builder.Property(s => s.CurrentVersionId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CatalogProduct>().WithMany().HasForeignKey(s => s.ProductId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.TenantId, s.ProductId, s.Language });
    }
}

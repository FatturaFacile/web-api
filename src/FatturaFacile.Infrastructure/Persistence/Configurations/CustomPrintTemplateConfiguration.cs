// <copyright file="CustomPrintTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomPrintTemplate"/>.</summary>
public sealed class CustomPrintTemplateConfiguration : IEntityTypeConfiguration<CustomPrintTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomPrintTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("print_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Code).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(2000);
        _ = builder.Property(e => e.Language).HasMaxLength(5);
        _ = builder.Property(e => e.Brand).HasMaxLength(120);
        _ = builder.Property(e => e.ProductLine).HasMaxLength(120);
        _ = builder.Property(e => e.PageFormat).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Orientation).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.MarginsJson);
        _ = builder.Property(e => e.FontsJson);
        _ = builder.Property(e => e.PaletteJson);
        _ = builder.Property(e => e.BlocksJson).IsRequired();
        _ = builder.Property(e => e.CustomCss);
        _ = builder.Property(e => e.IsDefault);
        _ = builder.Property(e => e.IsSystem);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Version);
        _ = builder.HasIndex(e => new { e.TenantId, e.DocumentType, e.Code }).IsUnique();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

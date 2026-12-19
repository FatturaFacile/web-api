// <copyright file="PrintDocumentTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrintDocumentTemplate"/> to the print_document_templates table.</summary>
public sealed class PrintDocumentTemplateConfiguration : IEntityTypeConfiguration<PrintDocumentTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrintDocumentTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("print_document_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LetterheadProfileId);
        _ = builder.Property(e => e.Name).HasMaxLength(160);
        _ = builder.Property(e => e.Description);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(40);
        _ = builder.Property(e => e.PageSize).HasMaxLength(20);
        _ = builder.Property(e => e.CustomWidthMm).HasPrecision(8, 2);
        _ = builder.Property(e => e.CustomHeightMm).HasPrecision(8, 2);
        _ = builder.Property(e => e.Orientation).HasMaxLength(12);
        _ = builder.Property(e => e.LayoutSchemaJson);
        _ = builder.Property(e => e.CssPrintStyles);
        _ = builder.Property(e => e.IsDefaultForTenant);
        _ = builder.Property(e => e.IsSystem);
        _ = builder.Property(e => e.SystemKey).HasMaxLength(80);
        _ = builder.Property(e => e.VersionNumber);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.DocumentType });
        _ = builder.HasIndex(e => e.SystemKey);
    }
}

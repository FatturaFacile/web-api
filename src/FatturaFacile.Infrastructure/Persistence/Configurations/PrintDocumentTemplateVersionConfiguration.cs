// <copyright file="PrintDocumentTemplateVersionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrintDocumentTemplateVersion"/> to the print_document_template_versions table.</summary>
public sealed class PrintDocumentTemplateVersionConfiguration : IEntityTypeConfiguration<PrintDocumentTemplateVersion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrintDocumentTemplateVersion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("print_document_template_versions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TemplateId);
        _ = builder.Property(e => e.VersionNumber);
        _ = builder.Property(e => e.LayoutSchemaJson);
        _ = builder.Property(e => e.CssPrintStyles);
        _ = builder.Property(e => e.ProtectedZonesSnapshotJson);
        _ = builder.Property(e => e.GeometrySnapshotJson);
        _ = builder.Property(e => e.ChangeSummary).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TemplateId, e.VersionNumber });
    }
}

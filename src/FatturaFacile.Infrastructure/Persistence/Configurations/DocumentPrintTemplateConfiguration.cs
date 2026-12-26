// <copyright file="DocumentPrintTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DocumentPrintTemplate"/>.</summary>
public sealed class DocumentPrintTemplateConfiguration : IEntityTypeConfiguration<DocumentPrintTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DocumentPrintTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("document_print_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.PrintTemplateId);
        _ = builder.HasIndex(e => new { e.TenantId, e.DocumentType, e.DocumentId }).IsUnique();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

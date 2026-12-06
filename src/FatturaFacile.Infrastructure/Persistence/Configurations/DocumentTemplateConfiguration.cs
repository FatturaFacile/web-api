// <copyright file="DocumentTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DocumentTemplate"/> to "document_templates" (Laravel migration "create_document_templates_table").
/// </summary>
public sealed class DocumentTemplateConfiguration : IEntityTypeConfiguration<DocumentTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DocumentTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("document_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.DocumentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(t => t.LogoDataUri);
        _ = builder.Property(t => t.PrimaryColor).HasMaxLength(7);
        _ = builder.Property(t => t.SecondaryColor).HasMaxLength(7);
        _ = builder.Property(t => t.FooterText).HasMaxLength(DocumentTemplate.FooterMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => new { t.TenantId, t.DocumentType }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

// <copyright file="CertifiedReplyTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.CertifiedMail;

/// <summary>
/// Maps <see cref="CertifiedReplyTemplate"/> to the certified_reply_templates table.
/// </summary>
public sealed class CertifiedReplyTemplateConfiguration : IEntityTypeConfiguration<CertifiedReplyTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CertifiedReplyTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("certified_reply_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Code).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.SubjectTemplate).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.BodyTemplate).IsRequired();
        _ = builder.Property(e => e.ApplicableCategories).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code, e.Locale });
    }
}

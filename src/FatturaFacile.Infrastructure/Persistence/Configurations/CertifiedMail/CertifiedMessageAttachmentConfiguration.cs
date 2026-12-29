// <copyright file="CertifiedMessageAttachmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.CertifiedMail;

/// <summary>
/// Maps <see cref="CertifiedMessageAttachment"/> to the certified_message_attachments table.
/// </summary>
public sealed class CertifiedMessageAttachmentConfiguration : IEntityTypeConfiguration<CertifiedMessageAttachment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CertifiedMessageAttachment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("certified_message_attachments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.MimeType).HasMaxLength(120);
        _ = builder.Property(e => e.Sha256).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.StoragePath).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CertifiedMessage>().WithMany().HasForeignKey(e => e.MessageId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.MessageId });
    }
}

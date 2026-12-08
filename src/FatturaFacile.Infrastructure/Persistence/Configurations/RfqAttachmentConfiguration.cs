// <copyright file="RfqAttachmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RfqAttachment"/> to "procurement_rfq_attachments".
/// </summary>
public sealed class RfqAttachmentConfiguration : IEntityTypeConfiguration<RfqAttachment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RfqAttachment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("procurement_rfq_attachments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.FileSizeBytes);
        _ = builder.Property(a => a.FileName).HasMaxLength(255).IsRequired();
        _ = builder.Property(a => a.MimeType).HasMaxLength(120).IsRequired();
        _ = builder.Property(a => a.StoragePath).HasMaxLength(500).IsRequired();
        _ = builder.Property(a => a.Sha256Hash).HasMaxLength(64).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Rfq>().WithMany().HasForeignKey(a => a.RfqId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.TenantId, a.RfqId });
    }
}

// <copyright file="PortalAttachmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Portal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortalAttachment"/> to "attachments".
/// </summary>
public sealed class PortalAttachmentConfiguration : IEntityTypeConfiguration<PortalAttachment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortalAttachment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("attachments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AttachableType).HasMaxLength(PortalAttachment.TextMaxLength).IsRequired();
        _ = builder.Property(e => e.AttachableId).IsRequired();
        _ = builder.Property(e => e.OriginalName).HasMaxLength(PortalAttachment.TextMaxLength).IsRequired();
        _ = builder.Property(e => e.StoragePath).HasMaxLength(PortalAttachment.PathMaxLength).IsRequired();
        _ = builder.Property(e => e.MimeType).HasMaxLength(PortalAttachment.TextMaxLength).IsRequired();
        _ = builder.Property(e => e.SizeBytes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AttachableType, e.AttachableId });
    }
}

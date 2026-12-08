// <copyright file="SdiReceiptNotificationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SdiReceiptNotification"/> to the Laravel table "sdi_notifications".
/// </summary>
public sealed class SdiReceiptNotificationConfiguration : IEntityTypeConfiguration<SdiReceiptNotification>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SdiReceiptNotification> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sdi_notifications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.FpaDocumentId);
        _ = builder.Property(e => e.NotificationType).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.SdiIdentifier).HasMaxLength(64);
        _ = builder.Property(e => e.SdiMessageId).HasMaxLength(64);
        _ = builder.Property(e => e.OutcomeCode).HasMaxLength(10);
        _ = builder.Property(e => e.ErrorCodes);
        _ = builder.Property(e => e.RawXmlPath).HasMaxLength(512);
        _ = builder.Property(e => e.ReceivedAt);
        _ = builder.Property(e => e.ProcessedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FpaDocument>().WithMany().HasForeignKey(e => e.FpaDocumentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.FpaDocumentId });
        _ = builder.HasIndex(e => new { e.FpaDocumentId, e.NotificationType });
    }
}

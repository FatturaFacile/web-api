// <copyright file="ArubaNotificationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ArubaNotification"/> to the aruba_notifications table.</summary>
public sealed class ArubaNotificationConfiguration : IEntityTypeConfiguration<ArubaNotification>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ArubaNotification> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("aruba_notifications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ArubaTransmissionId);
        _ = builder.Property(e => e.Direction).HasMaxLength(3);
        _ = builder.Property(e => e.NotifyType).HasMaxLength(10);
        _ = builder.Property(e => e.Filename).HasMaxLength(255);
        _ = builder.Property(e => e.InvoiceFilename).HasMaxLength(255);
        _ = builder.Property(e => e.SdiId).HasMaxLength(60);
        _ = builder.Property(e => e.Result).HasMaxLength(60);
        _ = builder.Property(e => e.OutcomeCode).HasMaxLength(60);
        _ = builder.Property(e => e.NotifiedAt);
        _ = builder.Property(e => e.XmlContent);
        _ = builder.HasOne<ArubaTransmission>().WithMany().HasForeignKey(e => e.ArubaTransmissionId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.ArubaTransmissionId });
    }
}

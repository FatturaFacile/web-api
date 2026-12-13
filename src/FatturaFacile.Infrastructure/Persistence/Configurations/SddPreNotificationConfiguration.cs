// <copyright file="SddPreNotificationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SddPreNotification"/> to the "sdd_prenotifications" table.</summary>
public sealed class SddPreNotificationConfiguration : IEntityTypeConfiguration<SddPreNotification>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SddPreNotification> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sdd_prenotifications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MandateId);
        _ = builder.Property(e => e.ReceivableItemId);
        _ = builder.Property(e => e.MandateReference).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.CollectionDate);
        _ = builder.Property(e => e.Channel).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Recipient).HasMaxLength(255);
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.NoticeDays);
        _ = builder.Property(e => e.Body);
        _ = builder.Property(e => e.Error).HasMaxLength(255);
        _ = builder.Property(e => e.NotifiedAt);
        _ = builder.HasIndex(e => e.ReceivableItemId);
        _ = builder.HasOne<SddMandate>().WithMany().HasForeignKey(e => e.MandateId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

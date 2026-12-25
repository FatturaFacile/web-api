// <copyright file="OccasionalInlNotificationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.WithholdingRecipients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OccasionalInlNotification"/> to the fiscal_occasional_inl_notifications table.</summary>
public sealed class OccasionalInlNotificationConfiguration : IEntityTypeConfiguration<OccasionalInlNotification>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OccasionalInlNotification> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fiscal_occasional_inl_notifications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RecipientProfileId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.WorkStartDate);
        _ = builder.Property(e => e.WorkEndDate);
        _ = builder.Property(e => e.ActivityDescription).HasMaxLength(2000).IsRequired();
        _ = builder.Property(e => e.WorkPlace).HasMaxLength(200);
        _ = builder.Property(e => e.EstimatedCompensation).HasPrecision(14, 2);
        _ = builder.Property(e => e.SentAt);
        _ = builder.Property(e => e.ProtocolReference).HasMaxLength(120);
        _ = builder.Property(e => e.Payload);
        _ = builder.Property(e => e.Xml);
        _ = builder.HasIndex(e => new { e.TenantId, e.RecipientProfileId, e.Status });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RecipientProfile>().WithMany().HasForeignKey(e => e.RecipientProfileId).OnDelete(DeleteBehavior.Cascade);
    }
}

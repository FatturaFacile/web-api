// <copyright file="SddCollectionItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SddCollectionItem"/> to the "sdd_collection_items" table.</summary>
public sealed class SddCollectionItemConfiguration : IEntityTypeConfiguration<SddCollectionItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SddCollectionItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sdd_collection_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BatchId);
        _ = builder.Property(e => e.MandateId);
        _ = builder.Property(e => e.ReceivableItemId);
        _ = builder.Property(e => e.PreNotificationId);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.SequenceType).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.EndToEndId).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.RemittanceInfo).HasMaxLength(140);
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.ReturnReasonCode).HasMaxLength(8);
        _ = builder.Property(e => e.ReturnedAt);
        _ = builder.Property(e => e.AnnouncedMandateReference).HasMaxLength(35);
        _ = builder.Property(e => e.AnnouncedDebtorIban).HasMaxLength(34);
        _ = builder.Property(e => e.PriorCollectionDate);
        _ = builder.HasIndex(e => e.Status);
        _ = builder.HasIndex(e => e.ReceivableItemId);
        _ = builder.HasIndex(e => new { e.TenantId, e.EndToEndId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<SddCollectionBatch>().WithMany().HasForeignKey(e => e.BatchId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

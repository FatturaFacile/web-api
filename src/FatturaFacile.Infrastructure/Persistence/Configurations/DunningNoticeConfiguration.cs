// <copyright file="DunningNoticeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DunningNotice"/> to the Laravel table "dc_notices".</summary>
public sealed class DunningNoticeConfiguration : IEntityTypeConfiguration<DunningNotice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningNotice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dc_notices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Number).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Level);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Principal).HasPrecision(15, 2);
        _ = builder.Property(e => e.Interest).HasPrecision(15, 2);
        _ = builder.Property(e => e.Fee).HasPrecision(15, 2);
        _ = builder.Property(e => e.Total).HasPrecision(15, 2);
        _ = builder.Property(e => e.IssuedOn);
        _ = builder.Property(e => e.NewDueDate);
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Subject).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Body);
        _ = builder.Property(e => e.BatchId);
        _ = builder.Property(e => e.PecMessageId).HasMaxLength(255);
        _ = builder.Property(e => e.SentAt);
        _ = builder.Property(e => e.Error);
        _ = builder.Property(e => e.Attempts);
        _ = builder.Property(e => e.ChargeReceivableItemId);
        _ = builder.HasOne<DunningBatch>().WithMany().HasForeignKey(e => e.BatchId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.Status });
        _ = builder.HasIndex(e => e.PecMessageId);
        _ = builder.HasIndex(e => e.BatchId);
    }
}

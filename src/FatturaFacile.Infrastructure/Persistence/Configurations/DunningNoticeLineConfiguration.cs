// <copyright file="DunningNoticeLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DunningNoticeLine"/> to the Laravel table "dc_notice_lines".</summary>
public sealed class DunningNoticeLineConfiguration : IEntityTypeConfiguration<DunningNoticeLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningNoticeLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dc_notice_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.NoticeId);
        _ = builder.Property(e => e.ReceivableItemId);
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(100);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.Principal).HasPrecision(15, 2);
        _ = builder.Property(e => e.Interest).HasPrecision(15, 2);
        _ = builder.Property(e => e.InterestDays);
        _ = builder.Property(e => e.RatePercent).HasPrecision(9, 4);
        _ = builder.HasOne<DunningNotice>().WithMany().HasForeignKey(e => e.NoticeId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.NoticeId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ReceivableItemId });
    }
}

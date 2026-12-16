// <copyright file="DunningPecReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DunningPecReceipt"/> to the Laravel table "dc_pec_receipts".</summary>
public sealed class DunningPecReceiptConfiguration : IEntityTypeConfiguration<DunningPecReceipt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningPecReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dc_pec_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.NoticeId);
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.MessageId).HasMaxLength(255);
        _ = builder.Property(e => e.ReceivedAt);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.AttachmentPath).HasMaxLength(500);
        _ = builder.HasOne<DunningNotice>().WithMany().HasForeignKey(e => e.NoticeId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.NoticeId });
    }
}

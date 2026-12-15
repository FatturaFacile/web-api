// <copyright file="CollectionRemittanceItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollectionRemittances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CollectionRemittanceItem"/> to the Laravel table "collection_remittance_items".</summary>
public sealed class CollectionRemittanceItemConfiguration : IEntityTypeConfiguration<CollectionRemittanceItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CollectionRemittanceItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("collection_remittance_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BatchId);
        _ = builder.Property(e => e.InstallmentId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.MandateId);
        _ = builder.Property(e => e.Amount).HasPrecision(14, 2);
        _ = builder.Property(e => e.AdvanceAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.FeeAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.RefundWindowEndsAt);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.SequenceType).HasMaxLength(4);
        _ = builder.Property(e => e.EndToEndId).HasMaxLength(35);
        _ = builder.Property(e => e.QrrReference).HasMaxLength(27);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.MandateReference).HasMaxLength(35);
        _ = builder.Property(e => e.DebtorIban).HasMaxLength(34);
        _ = builder.Property(e => e.DebtorAbi).HasMaxLength(5);
        _ = builder.Property(e => e.DebtorCab).HasMaxLength(5);
        _ = builder.HasIndex(e => new { e.TenantId, e.EndToEndId });
        _ = builder.Property(e => e.SettledAt);
        _ = builder.Property(e => e.SettlementJournalEntryId);
        _ = builder.HasOne<CollectionRemittanceBatch>().WithMany().HasForeignKey(e => e.BatchId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DirectDebitMandate>().WithMany().HasForeignKey(e => e.MandateId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.InstallmentId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.BatchId });
    }
}

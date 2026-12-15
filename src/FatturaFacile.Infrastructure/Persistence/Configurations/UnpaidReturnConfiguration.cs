// <copyright file="UnpaidReturnConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollectionRemittances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="UnpaidReturn"/> to the Laravel table "collection_unpaid_returns".</summary>
public sealed class UnpaidReturnConfiguration : IEntityTypeConfiguration<UnpaidReturn>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UnpaidReturn> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("collection_unpaid_returns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BatchId);
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.OriginalInstallmentId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.ReturnType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RTransaction).HasMaxLength(12);
        _ = builder.Property(e => e.ReasonCode).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ReasonSource).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.ReturnDate);
        _ = builder.Property(e => e.OriginalAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.BankCharges).HasPrecision(14, 2);
        _ = builder.Property(e => e.PenaltyRebill).HasPrecision(14, 2);
        _ = builder.Property(e => e.ReopenedInstallmentId);
        _ = builder.Property(e => e.PenaltyDebitNoteId);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.InputChannel).HasMaxLength(8).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.ReturnDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.BatchId });
    }
}

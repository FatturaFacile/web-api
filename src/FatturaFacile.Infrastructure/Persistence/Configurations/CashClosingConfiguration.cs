// <copyright file="CashClosingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CashClosing"/> to the Laravel table "treasury_cash_closings". A day of a register closes once.
/// </summary>
public sealed class CashClosingConfiguration : IEntityTypeConfiguration<CashClosing>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CashClosing> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("treasury_cash_closings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CashRegisterId).IsRequired();
        _ = builder.Property(e => e.ClosingDate).IsRequired();
        _ = builder.Property(e => e.OpeningBalance).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalIn).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalOut).HasPrecision(15, 2);
        _ = builder.Property(e => e.ExpectedBalance).HasPrecision(15, 2);
        _ = builder.Property(e => e.CountedBalance).HasPrecision(15, 2);
        _ = builder.Property(e => e.Difference).HasPrecision(15, 2);
        _ = builder.Property(e => e.DifferenceJournalEntryId);
        _ = builder.Property(e => e.Notes).HasMaxLength(CashClosing.NotesMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CashRegister>().WithMany().HasForeignKey(e => e.CashRegisterId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<JournalEntry>().WithMany().HasForeignKey(e => e.DifferenceJournalEntryId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.CashRegisterId, e.ClosingDate }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

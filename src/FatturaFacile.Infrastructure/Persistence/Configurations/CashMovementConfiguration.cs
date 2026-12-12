// <copyright file="CashMovementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CashMovement"/> to the Laravel table "treasury_cash_movements". The client key is unique in the tenant.
/// </summary>
public sealed class CashMovementConfiguration : IEntityTypeConfiguration<CashMovement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CashMovement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("treasury_cash_movements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CashRegisterId).IsRequired();
        _ = builder.Property(e => e.MovementDate).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.PaymentMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.CounterAccountId).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(CashMovement.DescriptionMaxLength).IsRequired();
        _ = builder.Property(e => e.Reference).HasMaxLength(CashMovement.ReferenceMaxLength);
        _ = builder.Property(e => e.IdempotencyKey).HasMaxLength(CashMovement.IdempotencyKeyMaxLength).IsRequired();
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CashRegister>().WithMany().HasForeignKey(e => e.CashRegisterId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(e => e.CounterAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<JournalEntry>().WithMany().HasForeignKey(e => e.JournalEntryId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.IdempotencyKey }).IsUnique();
        _ = builder.HasIndex(e => new { e.CashRegisterId, e.MovementDate });
    }
}

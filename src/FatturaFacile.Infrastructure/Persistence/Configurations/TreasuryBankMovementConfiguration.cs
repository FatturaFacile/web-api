// <copyright file="TreasuryBankMovementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TreasuryBankMovement"/> to the Laravel table "treasury_bank_movements". The client key is unique in the tenant.
/// </summary>
public sealed class TreasuryBankMovementConfiguration : IEntityTypeConfiguration<TreasuryBankMovement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TreasuryBankMovement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("treasury_bank_movements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MovementType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.BankAccountId).IsRequired();
        _ = builder.Property(e => e.CounterBankAccountId);
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.MovementDate).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(TreasuryBankMovement.DescriptionMaxLength).IsRequired();
        _ = builder.Property(e => e.IdempotencyKey).HasMaxLength(TreasuryBankMovement.IdempotencyKeyMaxLength).IsRequired();
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BankAccount>().WithMany().HasForeignKey(e => e.BankAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<BankAccount>().WithMany().HasForeignKey(e => e.CounterBankAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<JournalEntry>().WithMany().HasForeignKey(e => e.JournalEntryId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.IdempotencyKey }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.MovementDate });
        _ = builder.HasIndex(e => e.BankAccountId);
        _ = builder.HasIndex(e => e.CounterBankAccountId);
    }
}

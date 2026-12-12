// <copyright file="BankFxRevaluationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BankFxRevaluation"/> to the Laravel table "fx_revaluations": one per bank account and period end.
/// </summary>
public sealed class BankFxRevaluationConfiguration : IEntityTypeConfiguration<BankFxRevaluation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BankFxRevaluation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fx_revaluations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BankAccountId).IsRequired();
        _ = builder.Property(e => e.PeriodEndDate).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ClosingRate).HasPrecision(18, 6);
        _ = builder.Property(e => e.ForeignAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.BookValueBase).HasPrecision(18, 2);
        _ = builder.Property(e => e.RevaluedMarketBase).HasPrecision(18, 2);
        _ = builder.Property(e => e.UnrealizedGainLoss).HasPrecision(18, 2);
        _ = builder.Property(e => e.GlJournalEntryId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BankAccount>().WithMany().HasForeignKey(e => e.BankAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.BankAccountId, e.PeriodEndDate }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

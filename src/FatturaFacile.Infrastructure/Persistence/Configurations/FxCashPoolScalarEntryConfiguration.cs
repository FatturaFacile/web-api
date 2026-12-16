// <copyright file="FxCashPoolScalarEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxCashPoolScalarEntry"/> to the Laravel table "fxh_cash_pool_scalar_entries".</summary>
public sealed class FxCashPoolScalarEntryConfiguration : IEntityTypeConfiguration<FxCashPoolScalarEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxCashPoolScalarEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_cash_pool_scalar_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PoolId);
        _ = builder.Property(e => e.ParticipantId);
        _ = builder.Property(e => e.SweepId);
        _ = builder.Property(e => e.ValueDate);
        _ = builder.Property(e => e.MovementAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.BalanceAfter).HasPrecision(18, 2);
        _ = builder.Property(e => e.EntryType).HasMaxLength(16).IsRequired();
        _ = builder.HasOne<FxCashPool>().WithMany().HasForeignKey(e => e.PoolId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FxCashPoolParticipant>().WithMany().HasForeignKey(e => e.ParticipantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ParticipantId, e.ValueDate });
    }
}

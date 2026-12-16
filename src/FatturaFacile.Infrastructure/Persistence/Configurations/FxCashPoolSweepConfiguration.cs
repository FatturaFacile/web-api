// <copyright file="FxCashPoolSweepConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxCashPoolSweep"/> to the Laravel table "fxh_cash_pool_sweeps".</summary>
public sealed class FxCashPoolSweepConfiguration : IEntityTypeConfiguration<FxCashPoolSweep>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxCashPoolSweep> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_cash_pool_sweeps");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PoolId);
        _ = builder.Property(e => e.ParticipantId);
        _ = builder.Property(e => e.RunId);
        _ = builder.Property(e => e.SweepDate);
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.IsVirtual);
        _ = builder.Property(e => e.BalanceBefore).HasPrecision(18, 2);
        _ = builder.Property(e => e.TransferAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.BalanceAfter).HasPrecision(18, 2);
        _ = builder.Property(e => e.AppliedRate).HasPrecision(10, 4);
        _ = builder.Property(e => e.SafeHarbourStatus).HasMaxLength(16).IsRequired();
        _ = builder.HasOne<FxCashPool>().WithMany().HasForeignKey(e => e.PoolId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FxCashPoolParticipant>().WithMany().HasForeignKey(e => e.ParticipantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PoolId, e.SweepDate });
        _ = builder.HasIndex(e => e.RunId);
    }
}

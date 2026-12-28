// <copyright file="PosSessionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="PosSession"/>.</summary>
public sealed class PosSessionConfiguration : IEntityTypeConfiguration<PosSession>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PosSession> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pos_sessions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.PosTerminalId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.OpenedAt);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.OpeningFloat).HasPrecision(15, 2);
        _ = builder.Property(e => e.ClosingCash).HasPrecision(15, 2);
        _ = builder.Property(e => e.ExpectedCash).HasPrecision(15, 2);
        _ = builder.Property(e => e.CashDifference).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalSales).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(1000);
        _ = builder.Property(e => e.ClosingStartedAt);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.ClientOfflineUuid);
        _ = builder.Property(e => e.LastMovementAt);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.PosTerminalId, e.Status });
        _ = builder.HasIndex(e => e.PosTerminalId).IsUnique().HasFilter("status IN ('open', 'closing_control') AND deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ClientOfflineUuid }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

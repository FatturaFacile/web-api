// <copyright file="PosCashMovementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="PosCashMovement"/>.</summary>
public sealed class PosCashMovementConfiguration : IEntityTypeConfiguration<PosCashMovement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PosCashMovement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pos_cash_movements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.PosSessionId);
        _ = builder.Property(e => e.ClientOfflineUuid);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Type).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Reason).HasMaxLength(255);
        _ = builder.Property(e => e.Reference).HasMaxLength(120);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.ClientOfflineUuid }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.PosSessionId, e.Type });
    }
}

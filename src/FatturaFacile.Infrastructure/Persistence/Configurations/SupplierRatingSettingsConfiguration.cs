// <copyright file="SupplierRatingSettingsConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierMaster;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SupplierRatingSettings"/> to "supplier_rating_settings".</summary>
public sealed class SupplierRatingSettingsConfiguration : IEntityTypeConfiguration<SupplierRatingSettings>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierRatingSettings> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_rating_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BlockModeCreate).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.BlockModeApprove).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.BlockModeIssue).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.BlockModePayment).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.AlertDays).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.MinimumScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.OtifTolerancePercent).HasPrecision(5, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId).IsUnique();
    }
}

// <copyright file="ReturnsSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ReturnsSetting"/> to "returns_settings".
/// </summary>
public sealed class ReturnsSettingConfiguration : IEntityTypeConfiguration<ReturnsSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReturnsSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("returns_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.ReturnWindowDays);
        _ = builder.Property(s => s.WarrantyWindowDays);
        _ = builder.Property(s => s.DefaultRestockingFeePercent).HasPrecision(5, 2);
        _ = builder.Property(s => s.AdvanceReplacementSlaDays);
        _ = builder.Property(s => s.OutletDevaluationGradeBPercent).HasPrecision(5, 2);
        _ = builder.Property(s => s.OutletDevaluationGradeCPercent).HasPrecision(5, 2);
        _ = builder.Property(s => s.OutletWarehouseId);
        _ = builder.Property(s => s.ReasonCodesSeeded);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => s.TenantId);
    }
}

// <copyright file="CustomsDischargeMovementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.BondedWarehouses;

/// <summary>
/// Mapping of <see cref="CustomsDischargeMovement"/>.
/// </summary>
public sealed class CustomsDischargeMovementConfiguration : IEntityTypeConfiguration<CustomsDischargeMovement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsDischargeMovement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_discharge_movements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DischargeType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DischargeMrnNumber).HasMaxLength(18);
        _ = builder.Property(e => e.AllocationMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DischargedQuantity).HasPrecision(16, 4);
        _ = builder.Property(e => e.DischargedNetWeightKg).HasPrecision(16, 3);
        _ = builder.Property(e => e.ReleasedCustomsValue).HasPrecision(16, 2);
        _ = builder.Property(e => e.PaidDutyAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.PaidVatAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.ExtinguishedDutyAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.ExtinguishedVatAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.CguReleasedAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.UsualHandlingCode).HasMaxLength(40);
        _ = builder.Property(e => e.UsualHandlingNotes).HasMaxLength(2000);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CustomsWarehouseAuthorization>().WithMany().HasForeignKey(e => e.AuthorizationId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<BondedMrnLot>().WithMany().HasForeignKey(e => e.MrnLotId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.MrnLotId, e.DischargeDate });
    }
}

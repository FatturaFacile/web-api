// <copyright file="RtiCustodyMovementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ReturnableItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ReturnableItems;

/// <summary>
/// Mapping of <see cref="RtiCustodyMovement"/>.
/// </summary>
public sealed class RtiCustodyMovementConfiguration : IEntityTypeConfiguration<RtiCustodyMovement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RtiCustodyMovement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rti_custody_movements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MovementNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.MovementType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.CounterpartyType).HasMaxLength(20);
        _ = builder.Property(e => e.LinkedDocumentType).HasMaxLength(40);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.HazardClass).HasMaxLength(40);
        _ = builder.Property(e => e.AllergenFlags).HasMaxLength(900);
        _ = builder.Property(e => e.HazardOrAllergenNotes).HasMaxLength(2000);
        _ = builder.Property(e => e.Notes).HasMaxLength(4000);
        _ = builder.Property(e => e.Quantity).HasPrecision(14, 3);
        _ = builder.Property(e => e.DailyRateApplied).HasPrecision(12, 4);
        _ = builder.Property(e => e.ReplacementPriceApplied).HasPrecision(14, 2);
        _ = builder.Property(e => e.RemainingOpenQuantity).HasPrecision(14, 3);
        _ = builder.HasIndex(e => new { e.TenantId, e.MovementNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CounterpartyId });
        _ = builder.HasIndex(e => new { e.TenantId, e.UnitId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ContainerTypeId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

// <copyright file="CustomsShipmentRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsShipmentRequest"/> to the customs_shipment_requests table.</summary>
public sealed class CustomsShipmentRequestConfiguration : IEntityTypeConfiguration<CustomsShipmentRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsShipmentRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_shipment_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ServiceType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.OriginCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.DestinationCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.GrossWeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.VolumeM3).HasPrecision(12, 3);
        _ = builder.Property(e => e.Packages);
        _ = builder.Property(e => e.PickupOn);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.DossierId);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ContactId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CustomsDossier>().WithMany().HasForeignKey(e => e.DossierId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

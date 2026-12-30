// <copyright file="CustomsDossierDeliveryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsDossierDelivery"/> to the customs_dossier_deliveries table.</summary>
public sealed class CustomsDossierDeliveryConfiguration : IEntityTypeConfiguration<CustomsDossierDelivery>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsDossierDelivery> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_dossier_deliveries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DossierId);
        _ = builder.Property(e => e.DeliveryNoteId);
        _ = builder.Property(e => e.Packages);
        _ = builder.Property(e => e.GrossWeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.DeliveredOn);
        _ = builder.Property(e => e.Recipient).HasMaxLength(120);
        _ = builder.HasOne<CustomsDossier>().WithMany().HasForeignKey(e => e.DossierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DeliveryNote>().WithMany().HasForeignKey(e => e.DeliveryNoteId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.DossierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

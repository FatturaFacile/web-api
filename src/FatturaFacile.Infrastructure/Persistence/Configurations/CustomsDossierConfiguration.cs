// <copyright file="CustomsDossierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsDossier"/> to the customs_dossiers table.</summary>
public sealed class CustomsDossierConfiguration : IEntityTypeConfiguration<CustomsDossier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsDossier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_dossiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DossierNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CustomerContactId);
        _ = builder.Property(e => e.ConsolidationId);
        _ = builder.Property(e => e.ServiceType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.OriginCountry).HasMaxLength(2);
        _ = builder.Property(e => e.DestinationCountry).HasMaxLength(2);
        _ = builder.Property(e => e.Incoterms).HasMaxLength(3);
        _ = builder.Property(e => e.GrossWeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.VolumeM3).HasPrecision(12, 3);
        _ = builder.Property(e => e.Packages);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerContactId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<CustomsConsolidation>().WithMany().HasForeignKey(e => e.ConsolidationId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.DossierNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerContactId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

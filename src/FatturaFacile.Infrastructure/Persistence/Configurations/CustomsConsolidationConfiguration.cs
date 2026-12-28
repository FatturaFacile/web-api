// <copyright file="CustomsConsolidationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsConsolidation"/> to the customs_consolidations table.</summary>
public sealed class CustomsConsolidationConfiguration : IEntityTypeConfiguration<CustomsConsolidation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsConsolidation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_consolidations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Reference).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CarrierName).HasMaxLength(120);
        _ = builder.Property(e => e.DepartureOn);
        _ = builder.Property(e => e.FreightCost).HasPrecision(14, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.AllocatedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Reference }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

// <copyright file="GelatoOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ArtisanalGelato;

/// <summary>Maps <see cref="GelatoOrder"/> to the gelato_assorted_box_and_cake_orders table.</summary>
public sealed class GelatoOrderConfiguration : IEntityTypeConfiguration<GelatoOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GelatoOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gelato_assorted_box_and_cake_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.OrderNumber).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.CustomerName).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.CustomerPhone).HasMaxLength(40);
        _ = builder.Property(e => e.ComponentsJson).HasColumnName("components").IsRequired();
        _ = builder.Property(e => e.TotalPrice).HasPrecision(12, 2);
        _ = builder.Property(e => e.ComponentCost).HasPrecision(12, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.PickupAt);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.PickupAt });
    }
}

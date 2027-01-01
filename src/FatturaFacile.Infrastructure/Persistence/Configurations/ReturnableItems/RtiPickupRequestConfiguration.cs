// <copyright file="RtiPickupRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ReturnableItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ReturnableItems;

/// <summary>
/// Mapping of <see cref="RtiPickupRequest"/>.
/// </summary>
public sealed class RtiPickupRequestConfiguration : IEntityTypeConfiguration<RtiPickupRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RtiPickupRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rti_pickup_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RequestNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.CounterpartyType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PreferredTimeWindow).HasMaxLength(40);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.RouteReference).HasMaxLength(80);
        _ = builder.Property(e => e.RequestedVia).HasMaxLength(20).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.RequestNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.CounterpartyId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

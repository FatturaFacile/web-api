// <copyright file="RtiMovementAllocationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ReturnableItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ReturnableItems;

/// <summary>
/// Mapping of <see cref="RtiMovementAllocation"/>.
/// </summary>
public sealed class RtiMovementAllocationConfiguration : IEntityTypeConfiguration<RtiMovementAllocation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RtiMovementAllocation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rti_movement_allocations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Quantity).HasPrecision(14, 3);
        _ = builder.HasIndex(e => new { e.TenantId, e.OutboundMovementId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ReturnMovementId });
        _ = builder.HasIndex(e => new { e.TenantId, e.BillingId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

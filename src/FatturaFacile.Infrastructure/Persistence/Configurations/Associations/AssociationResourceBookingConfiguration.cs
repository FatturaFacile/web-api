// <copyright file="AssociationResourceBookingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>EF Core mapping of <see cref="AssociationResourceBooking"/>.</summary>
public sealed class AssociationResourceBookingConfiguration : IEntityTypeConfiguration<AssociationResourceBooking>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationResourceBooking> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_resource_bookings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Title).HasMaxLength(255);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<AssociationResource>().WithMany().HasForeignKey(e => e.ResourceId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.StartsAt });
        _ = builder.HasIndex(e => new { e.ResourceId, e.StartsAt });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

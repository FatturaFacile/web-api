// <copyright file="AssociationAccessDeviceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationAccessDevice"/> to the assoc_access_devices table.
/// </summary>
public sealed class AssociationAccessDeviceConfiguration : IEntityTypeConfiguration<AssociationAccessDevice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationAccessDevice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_access_devices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.DeviceKey).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SecretHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationAccessArea>().WithMany().HasForeignKey(e => e.AreaId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.DeviceKey).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.AreaId });
    }
}

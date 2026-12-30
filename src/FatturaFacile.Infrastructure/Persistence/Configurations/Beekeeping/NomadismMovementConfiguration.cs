// <copyright file="NomadismMovementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Beekeeping;

/// <summary>Maps <see cref="NomadismMovement"/> to the bee_nomadism_movements table.</summary>
public sealed class NomadismMovementConfiguration : IEntityTypeConfiguration<NomadismMovement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<NomadismMovement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bee_nomadism_movements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DestinationLabel).HasMaxLength(200);
        _ = builder.Property(e => e.DestinationRegistryCode).HasMaxLength(60);
        _ = builder.Property(e => e.Counterpart).HasMaxLength(200);
        _ = builder.Property(e => e.TargetFlora).HasMaxLength(40);
        _ = builder.Property(e => e.Subject).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.VehiclePlate).HasMaxLength(20);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<Apiary>().WithMany().HasForeignKey(e => e.OriginApiaryId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Apiary>().WithMany().HasForeignKey(e => e.DestinationApiaryId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.DocumentNumber }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

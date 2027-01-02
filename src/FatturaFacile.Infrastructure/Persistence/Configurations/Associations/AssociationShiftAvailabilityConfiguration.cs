// <copyright file="AssociationShiftAvailabilityConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationShiftAvailability"/> to the "assoc_shift_availabilities" table.</summary>
public sealed class AssociationShiftAvailabilityConfiguration : IEntityTypeConfiguration<AssociationShiftAvailability>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationShiftAvailability> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_shift_availabilities");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasIndex(e => new { e.ShiftId, e.VolunteerId }).IsUnique();
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasOne<AssociationShift>().WithMany().HasForeignKey(e => e.ShiftId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationVolunteer>().WithMany().HasForeignKey(e => e.VolunteerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

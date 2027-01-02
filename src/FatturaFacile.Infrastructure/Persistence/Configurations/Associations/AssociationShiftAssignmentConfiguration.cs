// <copyright file="AssociationShiftAssignmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationShiftAssignment"/> to the "assoc_shift_assignments" table.</summary>
public sealed class AssociationShiftAssignmentConfiguration : IEntityTypeConfiguration<AssociationShiftAssignment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationShiftAssignment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_shift_assignments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired().IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.ShiftId });
        _ = builder.HasOne<AssociationShift>().WithMany().HasForeignKey(e => e.ShiftId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationVolunteer>().WithMany().HasForeignKey(e => e.VolunteerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

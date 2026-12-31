// <copyright file="ChildcareAttendanceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Childcare;

/// <summary>Maps <see cref="ChildcareAttendance"/> to the cc_attendances table.</summary>
public sealed class ChildcareAttendanceConfiguration : IEntityTypeConfiguration<ChildcareAttendance>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChildcareAttendance> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cc_attendances");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.Status).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.AbsenceReason).HasMaxLength(20);
        _ = builder.HasOne<ChildcareChild>().WithMany().HasForeignKey(e => e.ChildId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ChildcareReferencePerson>().WithMany().HasForeignKey(e => e.PickedUpBy).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.ChildId, e.Date }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Date });
    }
}

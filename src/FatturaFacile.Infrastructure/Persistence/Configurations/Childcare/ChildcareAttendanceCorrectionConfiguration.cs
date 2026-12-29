// <copyright file="ChildcareAttendanceCorrectionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Childcare;

/// <summary>Maps <see cref="ChildcareAttendanceCorrection"/> to the cc_attendance_corrections table.</summary>
public sealed class ChildcareAttendanceCorrectionConfiguration : IEntityTypeConfiguration<ChildcareAttendanceCorrection>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChildcareAttendanceCorrection> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cc_attendance_corrections");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.Field).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Reason).HasMaxLength(500).IsRequired();
        _ = builder.HasOne<ChildcareAttendance>().WithMany().HasForeignKey(e => e.AttendanceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AttendanceId });
    }
}

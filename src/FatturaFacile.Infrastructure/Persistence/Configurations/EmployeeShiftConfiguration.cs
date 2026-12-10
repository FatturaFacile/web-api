// <copyright file="EmployeeShiftConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the planned shifts of the employees (table "employee_shifts").
/// </summary>
public sealed class EmployeeShiftConfiguration : IEntityTypeConfiguration<EmployeeShift>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EmployeeShift> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("employee_shifts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.WorkSiteId);
        _ = builder.Property(e => e.StartsAt);
        _ = builder.Property(e => e.EndsAt);
        _ = builder.Property(e => e.ShiftType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(EmployeeShift.NotesMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WorkSite>().WithMany().HasForeignKey(e => e.WorkSiteId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.StartsAt }).HasDatabaseName("es_user_start_idx");
    }
}

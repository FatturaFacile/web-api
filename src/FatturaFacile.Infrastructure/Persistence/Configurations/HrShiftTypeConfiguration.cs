// <copyright file="HrShiftTypeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ShiftType"/> to the hr_shift_types table.</summary>
public sealed class HrShiftTypeConfiguration : IEntityTypeConfiguration<ShiftType>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ShiftType> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_shift_types");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.StartTime);
        _ = builder.Property(e => e.EndTime);
        _ = builder.Property(e => e.BreakMinutes);
        _ = builder.Property(e => e.IsPaidAbsence);
        _ = builder.Property(e => e.Color).HasMaxLength(9);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

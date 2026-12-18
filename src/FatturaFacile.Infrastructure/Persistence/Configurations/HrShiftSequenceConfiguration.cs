// <copyright file="HrShiftSequenceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ShiftSequence"/> to the hr_shift_sequences table.</summary>
public sealed class HrShiftSequenceConfiguration : IEntityTypeConfiguration<ShiftSequence>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ShiftSequence> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_shift_sequences");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.Pattern).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Steps).IsRequired();
        _ = builder.Property(e => e.SkipHolidays);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Name }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

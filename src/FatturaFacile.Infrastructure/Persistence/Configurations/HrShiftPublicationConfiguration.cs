// <copyright file="HrShiftPublicationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ShiftPublication"/> to the hr_shift_publications table.</summary>
public sealed class HrShiftPublicationConfiguration : IEntityTypeConfiguration<ShiftPublication>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ShiftPublication> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_shift_publications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PeriodFrom);
        _ = builder.Property(e => e.PeriodTo);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.ShiftCount);
        _ = builder.Property(e => e.EmployeeCount);
        _ = builder.Property(e => e.Violations);
        _ = builder.Property(e => e.AcknowledgementReason);
        _ = builder.Property(e => e.PublishedBy);
        _ = builder.Property(e => e.PublishedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.PublishedAt });
    }
}

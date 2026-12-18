// <copyright file="HrPunchImportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PunchImport"/>.</summary>
public sealed class HrPunchImportConfiguration : IEntityTypeConfiguration<PunchImport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PunchImport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_time_punch_imports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ReaderId).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.ExternalId).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.ClockEventId);
        _ = builder.Property(e => e.MealBookingId);
        _ = builder.Property(e => e.ImportedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.ReaderId, e.ExternalId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

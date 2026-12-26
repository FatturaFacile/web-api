// <copyright file="DataExportScheduleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DataExportSchedule"/>.</summary>
public sealed class DataExportScheduleConfiguration : IEntityTypeConfiguration<DataExportSchedule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DataExportSchedule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("export_schedules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Dataset).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Frequency).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Period).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.NextRunOn);
        _ = builder.Property(e => e.LastRunAt);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive, e.NextRunOn });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

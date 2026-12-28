// <copyright file="DataExportJobConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DataExportJob"/>.</summary>
public sealed class DataExportJobConfiguration : IEntityTypeConfiguration<DataExportJob>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DataExportJob> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("export_jobs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.ScheduleId);
        _ = builder.Property(e => e.Dataset).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PeriodFrom);
        _ = builder.Property(e => e.PeriodTo);
        _ = builder.Property(e => e.FileName).HasMaxLength(255);
        _ = builder.Property(e => e.ContentType).HasMaxLength(100);
        _ = builder.Property(e => e.StoragePath).HasMaxLength(255);
        _ = builder.Property(e => e.Error).HasMaxLength(1000);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.CreatedAt });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

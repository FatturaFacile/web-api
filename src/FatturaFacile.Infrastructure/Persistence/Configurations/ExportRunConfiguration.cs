// <copyright file="ExportRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the analytics export runs.</summary>
public sealed class ExportRunConfiguration : IEntityTypeConfiguration<ExportRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExportRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("analytics_export_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.UserId);
        _ = builder.Property(r => r.Dataset).HasMaxLength(40).IsRequired();
        _ = builder.Property(r => r.Format).HasMaxLength(10).IsRequired();
        _ = builder.Property(r => r.Locale).HasMaxLength(10);
        _ = builder.Property(r => r.Status).HasMaxLength(10).IsRequired();
        _ = builder.Property(r => r.ErrorMessage).HasMaxLength(1000);
        _ = builder.Property(r => r.FileName).HasMaxLength(255);
        _ = builder.Property(r => r.StoragePath).HasMaxLength(255);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.UserId, r.CreatedAt });
        _ = builder.HasIndex(r => new { r.TenantId, r.ScheduleId });
    }
}

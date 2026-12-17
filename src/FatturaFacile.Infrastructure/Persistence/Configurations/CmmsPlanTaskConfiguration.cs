// <copyright file="CmmsPlanTaskConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CmmsPlanTask"/>.</summary>
public sealed class CmmsPlanTaskConfiguration : IEntityTypeConfiguration<CmmsPlanTask>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CmmsPlanTask> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cmms_plan_tasks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PlanId).IsRequired();
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(2000);
        _ = builder.Property(e => e.TaskType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Unit).HasMaxLength(30);
        _ = builder.Property(e => e.MinValue).HasPrecision(16, 4);
        _ = builder.Property(e => e.MaxValue).HasPrecision(16, 4);
        _ = builder.Property(e => e.IsRequired);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<MaintenancePlan>().WithMany().HasForeignKey(e => e.PlanId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PlanId, e.Sequence });
    }
}

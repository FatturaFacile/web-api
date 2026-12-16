// <copyright file="ControllingJobConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ControllingJob"/> to the Laravel table "analytical_jobs".</summary>
public sealed class ControllingJobConfiguration : IEntityTypeConfiguration<ControllingJob>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ControllingJob> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("analytical_jobs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.SalesOrderId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.ContractValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.EstimatedCostBudget).HasPrecision(18, 4);
        _ = builder.HasIndex(e => e.CustomerId);
        _ = builder.HasIndex(e => e.SalesOrderId);
        _ = builder.HasIndex(e => e.CostCenterId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

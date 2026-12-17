// <copyright file="QualityControlPlanConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityControlPlan"/>.</summary>
public sealed class QualityControlPlanConfiguration : IEntityTypeConfiguration<QualityControlPlan>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<QualityControlPlan> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_control_plans");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.Version);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.ProductCategoryId);
        _ = builder.Property(e => e.TriggerStage).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SamplingMethod).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SamplingEveryN);
        _ = builder.Property(e => e.Aql).HasPrecision(8, 3);
        _ = builder.Property(e => e.InspectionLevel).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.IsMandatory);
        _ = builder.Property(e => e.Instructions).HasMaxLength(4000);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code, e.Version }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.TriggerStage, e.IsActive });
    }
}

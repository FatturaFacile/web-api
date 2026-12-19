// <copyright file="HrPipelineStageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PipelineStage"/> to the hr_pipeline_stages table.</summary>
public sealed class HrPipelineStageConfiguration : IEntityTypeConfiguration<PipelineStage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PipelineStage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_pipeline_stages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.SortOrder);
        _ = builder.Property(e => e.Outcome).HasMaxLength(20);
        _ = builder.HasIndex(e => new { e.TenantId, e.Name }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

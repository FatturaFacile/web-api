// <copyright file="CrmPipelineStageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmPipelineStage"/> to "crm_opportunity_stages".</summary>
public sealed class CrmPipelineStageConfiguration : IEntityTypeConfiguration<CrmPipelineStage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmPipelineStage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_opportunity_stages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Translations).HasMaxLength(2000);
        _ = builder.Property(e => e.ForecastCategory).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DefaultProbability).HasPrecision(5, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.PipelineId, e.Sequence });
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmPipeline>().WithMany().HasForeignKey(e => e.PipelineId).OnDelete(DeleteBehavior.SetNull);
    }
}

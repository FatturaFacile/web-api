// <copyright file="QualityRootCauseAnalysisConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityRootCauseAnalysis"/>.</summary>
public sealed class QualityRootCauseAnalysisConfiguration : IEntityTypeConfiguration<QualityRootCauseAnalysis>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualityRootCauseAnalysis> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_rca_analyses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.NonconformityId);
        _ = builder.Property(e => e.Method).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ProblemStatement).HasMaxLength(1000).IsRequired();
        _ = builder.Property(e => e.RootCause).HasMaxLength(4000);
        _ = builder.Property(e => e.VerificationNotes).HasMaxLength(4000);
        _ = builder.Property(e => e.Content).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ConcludedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.NonconformityId });
    }
}

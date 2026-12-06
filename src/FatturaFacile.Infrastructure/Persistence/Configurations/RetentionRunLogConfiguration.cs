// <copyright file="RetentionRunLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RetentionRunLog"/> to "privacy_retention_run_logs".
/// </summary>
public sealed class RetentionRunLogConfiguration : IEntityTypeConfiguration<RetentionRunLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RetentionRunLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_retention_run_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DryRun);
        _ = builder.Property(e => e.EvaluatedCount);
        _ = builder.Property(e => e.PurgedCount);
        _ = builder.Property(e => e.AnonymizedCount);
        _ = builder.Property(e => e.StatutorySkippedCount);
        _ = builder.Ignore(e => e.Details);
        _ = builder.Property<List<RetentionRunDetail>>("_details")
            .HasColumnName("details")
            .HasConversion(PrivacyGovernanceJsonConversions.RunDetailsConverter, PrivacyGovernanceJsonConversions.RunDetailsComparer);
        _ = builder.Property(e => e.StartedAt).IsRequired();
        _ = builder.Property(e => e.FinishedAt);

        _ = builder.HasIndex(e => new { e.TenantId, e.StartedAt });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

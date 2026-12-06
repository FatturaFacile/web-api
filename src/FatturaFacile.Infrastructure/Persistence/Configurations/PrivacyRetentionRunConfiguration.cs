// <copyright file="PrivacyRetentionRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PrivacyRetentionRun"/> to "privacy_retention_runs".
/// </summary>
public sealed class PrivacyRetentionRunConfiguration : IEntityTypeConfiguration<PrivacyRetentionRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrivacyRetentionRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_retention_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(x => x.TenantId);
        _ = builder.Property(x => x.PolicyId);
        _ = builder.Property(x => x.EntryKey).HasMaxLength(PrivacyRetentionPolicy.EntryKeyMaxLength).IsRequired();
        _ = builder.Property(x => x.DryRun);
        _ = builder.Property(x => x.MatchedCount);
        _ = builder.Property(x => x.ProcessedCount);
        _ = builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(x => x.StartedAt);
        _ = builder.Property(x => x.FinishedAt);
        _ = builder.Property(x => x.Details).HasConversion(PrivacyJsonConversions.JsonElementConverter, PrivacyJsonConversions.JsonElementComparer);
        _ = builder.Property(x => x.TriggeredBy);
        _ = builder.HasIndex(x => new { x.TenantId, x.StartedAt });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

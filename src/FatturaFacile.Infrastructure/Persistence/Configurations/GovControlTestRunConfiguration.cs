// <copyright file="GovControlTestRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GovControlTestRun"/> to "gov_control_test_runs".</summary>
public sealed class GovControlTestRunConfiguration : IEntityTypeConfiguration<GovControlTestRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GovControlTestRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gov_control_test_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ControlId);
        _ = builder.Property(e => e.TestedOn);
        _ = builder.Property(e => e.TesterId);
        _ = builder.Property(e => e.Result).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SampleSize);
        _ = builder.Property(e => e.ExceptionsFound);
        _ = builder.Property(e => e.Notes).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.Property(e => e.EvidenceDocumentIds)
            .HasConversion(
                ids => JsonSerializer.Serialize(ids, JsonSerializerOptions.Default),
                json => JsonSerializer.Deserialize<List<Guid>>(json, JsonSerializerOptions.Default) ?? new List<Guid>(),
                new ValueComparer<IList<Guid>>(
                    (left, right) => left!.SequenceEqual(right!),
                    ids => ids.Aggregate(0, (hash, id) => HashCode.Combine(hash, id)),
                    ids => ids.ToList()));
        _ = builder.Property(e => e.FindingId);
        _ = builder.HasOne<GovControl>().WithMany().HasForeignKey(e => e.ControlId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ControlId, e.TestedOn });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

// <copyright file="CustomsRetrievalRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsRetrievalRun"/> to the customs_retrieval_runs table.</summary>
public sealed class CustomsRetrievalRunConfiguration : IEntityTypeConfiguration<CustomsRetrievalRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsRetrievalRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_retrieval_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Gateway).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DateFrom);
        _ = builder.Property(e => e.DateTo);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ListedCount);
        _ = builder.Property(e => e.StoredCount);
        _ = builder.Property(e => e.DuplicateCount);
        _ = builder.Property(e => e.FailedCount);
        _ = builder.Property(e => e.Errors);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.FinishedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.StartedAt });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

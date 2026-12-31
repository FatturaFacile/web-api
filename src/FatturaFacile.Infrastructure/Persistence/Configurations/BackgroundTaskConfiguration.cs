// <copyright file="BackgroundTaskConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PlatformScalability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BackgroundTask"/>.</summary>
public sealed class BackgroundTaskConfiguration : IEntityTypeConfiguration<BackgroundTask>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BackgroundTask> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("background_tasks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Type).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Queue).HasMaxLength(30).IsRequired();

        // The status guards the claim: only one worker (or a cancellation) can leave a given status.
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.Title).HasMaxLength(200);
        _ = builder.Property(e => e.Progress);
        _ = builder.Property(e => e.TotalRows);
        _ = builder.Property(e => e.ProcessedRows);
        _ = builder.Property(e => e.FailedRows);
        _ = builder.Property(e => e.Attempts);
        _ = builder.Property(e => e.Parameters).IsRequired();
        _ = builder.Property(e => e.Result);
        _ = builder.Property(e => e.ErrorCode).HasMaxLength(60);
        _ = builder.Property(e => e.ErrorMessage).HasMaxLength(2000);
        _ = builder.Property(e => e.InputPath).HasMaxLength(255);
        _ = builder.Property(e => e.ArtifactPath).HasMaxLength(255);
        _ = builder.Property(e => e.ArtifactName).HasMaxLength(255);
        _ = builder.Property(e => e.ArtifactMime).HasMaxLength(100);
        _ = builder.Property(e => e.ErrorReportPath).HasMaxLength(255);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.FinishedAt);
        _ = builder.Property(e => e.CancelRequestedAt);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.Id });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

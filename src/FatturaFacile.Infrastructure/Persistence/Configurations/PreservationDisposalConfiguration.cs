// <copyright file="PreservationDisposalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PreservationDisposal"/> to the preservation_disposals table.</summary>
public sealed class PreservationDisposalConfiguration : IEntityTypeConfiguration<PreservationDisposal>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PreservationDisposal> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("preservation_disposals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PackageId);
        _ = builder.Property(e => e.ProposalId);
        _ = builder.Property(e => e.DocumentClass).HasMaxLength(40);
        _ = builder.Property(e => e.PackageName).HasMaxLength(190);
        _ = builder.Property(e => e.ItemsCount);
        _ = builder.Property(e => e.TotalBytes);
        _ = builder.Property(e => e.RetentionUntil);
        _ = builder.Property(e => e.ExpiryDate);
        _ = builder.Property(e => e.ManifestSha256).HasMaxLength(64);
        _ = builder.Property(e => e.ManifestJson);
        _ = builder.Property(e => e.FilesJson);
        _ = builder.Property(e => e.ProposedBy);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ExecutedBy);
        _ = builder.Property(e => e.ExecutedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.PackageId });
    }
}

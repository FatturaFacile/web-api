// <copyright file="QualityEvidenceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityEvidence"/>.</summary>
public sealed class QualityEvidenceConfiguration : IEntityTypeConfiguration<QualityEvidence>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualityEvidence> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_evidence");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.NonconformityId);
        _ = builder.Property(e => e.CapaActionId);
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Path).HasMaxLength(260).IsRequired();
        _ = builder.Property(e => e.OriginalName).HasMaxLength(250).IsRequired();
        _ = builder.Property(e => e.MimeType).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.SizeBytes);
        _ = builder.Property(e => e.Caption).HasMaxLength(255);
        _ = builder.Property(e => e.UploadedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.NonconformityId });
    }
}

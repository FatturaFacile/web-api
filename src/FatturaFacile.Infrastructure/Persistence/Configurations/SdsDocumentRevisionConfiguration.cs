// <copyright file="SdsDocumentRevisionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SdsDocumentRevision"/>.</summary>
public sealed class SdsDocumentRevisionConfiguration : IEntityTypeConfiguration<SdsDocumentRevision>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SdsDocumentRevision> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sds_document_revisions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.VersionNumber).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Language).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.FilePath).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.FileHashSha256).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.ChangeSummary).HasMaxLength(5000);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.RevisionDate);
        _ = builder.Property(e => e.EffectiveDate);
        _ = builder.Property(e => e.ReachCompliant);
        _ = builder.Property(e => e.OpchimCompliant);
        _ = builder.Property(e => e.IsExtendedSds);
        _ = builder.Property(e => e.PublishedByUserId);
        _ = builder.Property(e => e.PublishedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductId, e.Language, e.Status });
    }
}

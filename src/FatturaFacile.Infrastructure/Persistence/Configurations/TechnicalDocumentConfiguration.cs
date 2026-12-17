// <copyright file="TechnicalDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Plm;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TechnicalDocument"/> to plm_documents.</summary>
public sealed class TechnicalDocumentConfiguration : IEntityTypeConfiguration<TechnicalDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TechnicalDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("plm_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.RevisionId);
        _ = builder.Property(e => e.Code).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.CurrentVersion);
        _ = builder.Property(e => e.DecidedBy);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.DecisionComment).HasMaxLength(2000);
        _ = builder.Property(e => e.AuditTrailJson);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ItemId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.RevisionId });
    }
}

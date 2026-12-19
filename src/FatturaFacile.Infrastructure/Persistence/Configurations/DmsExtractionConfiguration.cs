// <copyright file="DmsExtractionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsExtraction"/> to the dms_extractions table.</summary>
public sealed class DmsExtractionConfiguration : IEntityTypeConfiguration<DmsExtraction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsExtraction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_extractions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.DocumentVersionId);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.Driver).HasMaxLength(50);
        _ = builder.Property(e => e.ProposedFieldsJson);
        _ = builder.Property(e => e.ConfirmedFieldsJson);
        _ = builder.Property(e => e.FailureReason).HasMaxLength(500);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.DecidedBy);
        _ = builder.HasOne<DmsDocument>().WithMany().HasForeignKey(e => e.DocumentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DmsDocumentVersion>().WithMany().HasForeignKey(e => e.DocumentVersionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.DocumentId);
        _ = builder.HasIndex(e => e.TenantId);
    }
}

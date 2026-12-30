// <copyright file="StatutoryArtifactConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.StatutoryFinancials;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="StatutoryArtifact"/> to "sfs_artifacts".</summary>
public sealed class StatutoryArtifactConfiguration : IEntityTypeConfiguration<StatutoryArtifact>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StatutoryArtifact> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sfs_artifacts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.DossierId);
        _ = builder.Property(a => a.Kind).HasMaxLength(40).IsRequired();
        _ = builder.Property(a => a.FileName).HasMaxLength(200).IsRequired();
        _ = builder.Property(a => a.MimeType).HasMaxLength(100).IsRequired();
        _ = builder.Property(a => a.SizeBytes);
        _ = builder.Property(a => a.Sha256).HasMaxLength(64).IsRequired();
        _ = builder.Property(a => a.StoragePath).HasMaxLength(400).IsRequired();
        _ = builder.Property(a => a.PdfaConformance).HasMaxLength(16);
        _ = builder.Property(a => a.VerificationJson);
        _ = builder.HasOne<StatutoryDossier>().WithMany().HasForeignKey(a => a.DossierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.TenantId, a.DossierId });
    }
}

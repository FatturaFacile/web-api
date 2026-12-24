// <copyright file="CustomsDossierDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsDossierDocument"/> to the customs_dossier_documents table.</summary>
public sealed class CustomsDossierDocumentConfiguration : IEntityTypeConfiguration<CustomsDossierDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsDossierDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_dossier_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DossierId);
        _ = builder.Property(e => e.DocumentKind).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.StoragePath).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.Sha256).HasMaxLength(64).IsRequired();
        _ = builder.HasOne<CustomsDossier>().WithMany().HasForeignKey(e => e.DossierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.DossierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

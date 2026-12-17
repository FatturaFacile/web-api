// <copyright file="CadImportSessionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Plm;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CadImportSession"/> to plm_cad_import_sessions.</summary>
public sealed class CadImportSessionConfiguration : IEntityTypeConfiguration<CadImportSession>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CadImportSession> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("plm_cad_import_sessions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SessionCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.TargetRevisionId);
        _ = builder.Property(e => e.TargetMbomId);
        _ = builder.Property(e => e.CadSourceSystem).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.SourceFileMetadataJson);
        _ = builder.Property(e => e.ParsedPartListJson).IsRequired();
        _ = builder.Property(e => e.NewPartsToCreateCount);
        _ = builder.Property(e => e.CreatedPartsJson);
        _ = builder.Property(e => e.ChangedQuantitiesJson);
        _ = builder.Property(e => e.RemovedPartsJson);
        _ = builder.Property(e => e.SideBySideDiffJson);
        _ = builder.Property(e => e.CostRollupJson);
        _ = builder.Property(e => e.ValidationWarningsJson);
        _ = builder.Property(e => e.Status).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.CommittedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.SessionCode });
    }
}

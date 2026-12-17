// <copyright file="TechnicalDossierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Plm;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TechnicalDossier"/> to plm_technical_dossiers.</summary>
public sealed class TechnicalDossierConfiguration : IEntityTypeConfiguration<TechnicalDossier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TechnicalDossier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("plm_technical_dossiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.RevisionId);
        _ = builder.Property(e => e.DossierCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.StrategyCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.MachineryDirectiveRef).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.CeDeclarationStatus).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.UkcaDeclarationStatus).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.OmacchMraChEuCompliant);
        _ = builder.Property(e => e.RohsCompliant);
        _ = builder.Property(e => e.ReachSvhcCompliant);
        _ = builder.Property(e => e.ConflictMineralsCompliant);
        _ = builder.Property(e => e.IsoAuditStandardsJson);
        _ = builder.Property(e => e.ChecklistItemsJson);
        _ = builder.Property(e => e.BomComplianceRollupJson);
        _ = builder.Property(e => e.LastEvaluatedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.RevisionId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

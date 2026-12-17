// <copyright file="ItemRevisionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Plm;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ItemRevision"/> to plm_item_revisions.</summary>
public sealed class ItemRevisionConfiguration : IEntityTypeConfiguration<ItemRevision>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItemRevision> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("plm_item_revisions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.Revision).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.LifecycleState).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.ParentRevisionId);
        _ = builder.Property(e => e.EngineeringPartNumber).HasMaxLength(80);
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.EbomStructureJson);
        _ = builder.Property(e => e.MbomId);
        _ = builder.Property(e => e.RoutingId);
        _ = builder.Property(e => e.CadDrawingPdfAndStepFileIds);
        _ = builder.Property(e => e.RohsAndReachCompliant);
        _ = builder.Property(e => e.ConflictMineralsCompliant);
        _ = builder.Property(e => e.TechnicalFileRef).HasMaxLength(120);
        _ = builder.Property(e => e.RegulatoryMetadataJson);
        _ = builder.Property(e => e.MesDrawingObsoleteWatermark);
        _ = builder.Property(e => e.SupersededByRevisionId);
        _ = builder.Property(e => e.AuditTrailJson);
        _ = builder.Property(e => e.ChangeSummary).HasMaxLength(2000);
        _ = builder.Property(e => e.ChangeOrderId);
        _ = builder.Property(e => e.EffectiveFrom);
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.Property(e => e.ObsoletedAt);
        _ = builder.Ignore(e => e.IsObsoleteForMes);
        _ = builder.HasIndex(e => new { e.TenantId, e.ItemId, e.Revision }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ItemId }, "ux_plm_item_revisions_in_production")
            .IsUnique()
            .HasFilter("deleted_at IS NULL AND lifecycle_state = 'ReleasedForProduction'");
        _ = builder.HasIndex(e => new { e.TenantId, e.ItemId, e.Status });
    }
}

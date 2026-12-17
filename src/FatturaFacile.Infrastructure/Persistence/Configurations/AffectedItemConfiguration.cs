// <copyright file="AffectedItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Plm;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AffectedItem"/> to plm_affected_items.</summary>
public sealed class AffectedItemConfiguration : IEntityTypeConfiguration<AffectedItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AffectedItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("plm_affected_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ChangeOrderId);
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.ToRevision).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ChangeSummary).HasMaxLength(2000);
        _ = builder.Property(e => e.DispositionRule).HasMaxLength(32);
        _ = builder.Property(e => e.CutoverMode).HasMaxLength(40);
        _ = builder.Property(e => e.EffectiveDate);
        _ = builder.Property(e => e.LotSerialCutover).HasMaxLength(80);
        _ = builder.Property(e => e.FromRevisionId);
        _ = builder.Property(e => e.TargetRevisionId);
        _ = builder.Property(e => e.QuarantinedLotsCount);
        _ = builder.Property(e => e.MesDrawingsObsoletedCount);
        _ = builder.HasIndex(e => new { e.TenantId, e.ChangeOrderId });
    }
}

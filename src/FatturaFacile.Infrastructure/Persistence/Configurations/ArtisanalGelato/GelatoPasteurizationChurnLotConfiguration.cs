// <copyright file="GelatoPasteurizationChurnLotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ArtisanalGelato;

/// <summary>Maps <see cref="GelatoPasteurizationChurnLot"/> to the gelato_pasteurization_churn_lots table.</summary>
public sealed class GelatoPasteurizationChurnLotConfiguration : IEntityTypeConfiguration<GelatoPasteurizationChurnLot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GelatoPasteurizationChurnLot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gelato_pasteurization_churn_lots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LotCode).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.Method).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.RecipeId);
        _ = builder.Property(e => e.ParentLotId);
        _ = builder.Property(e => e.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.OperatorId);
        _ = builder.Property(e => e.Equipment).HasMaxLength(64);
        _ = builder.Property(e => e.MixWeightGrams).HasPrecision(12, 2);
        _ = builder.Property(e => e.MixVolumeLiters).HasPrecision(10, 2);
        _ = builder.Property(e => e.GelatoVolumeLiters).HasPrecision(10, 2);
        _ = builder.Property(e => e.OverrunPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.YieldGrams).HasPrecision(12, 2);
        _ = builder.Property(e => e.YieldTubs);
        _ = builder.Property(e => e.AgedSince);
        _ = builder.Property(e => e.AgingMinutes);
        _ = builder.Property(e => e.HaccpReadingsJson).HasColumnName("haccp_readings");
        _ = builder.Property(e => e.HaccpPassed);
        _ = builder.Property(e => e.HaccpFindingsJson).HasColumnName("haccp_findings");
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.LotCode });
        _ = builder.HasIndex(e => new { e.TenantId, e.Kind, e.Status });
        _ = builder.HasIndex(e => e.ParentLotId);
    }
}

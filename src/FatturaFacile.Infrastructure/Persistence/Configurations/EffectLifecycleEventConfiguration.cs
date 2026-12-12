// <copyright file="EffectLifecycleEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EffectLifecycleEvent"/> to the Laravel table "effect_lifecycle_events".
/// </summary>
public sealed class EffectLifecycleEventConfiguration : IEntityTypeConfiguration<EffectLifecycleEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EffectLifecycleEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("effect_lifecycle_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PortfolioEffectId);
        _ = builder.Property(e => e.EventType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.FromStatus).HasMaxLength(30);
        _ = builder.Property(e => e.ToStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.Property(e => e.Amount).HasPrecision(16, 2);
        _ = builder.Property(e => e.Financials);
        _ = builder.Property(e => e.PrimaNotaId);
        _ = builder.Property(e => e.BillDiscountListId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.ProtestDossierId);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<PortfolioEffect>().WithMany().HasForeignKey(e => e.PortfolioEffectId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PortfolioEffectId, e.OccurredAt });
    }
}

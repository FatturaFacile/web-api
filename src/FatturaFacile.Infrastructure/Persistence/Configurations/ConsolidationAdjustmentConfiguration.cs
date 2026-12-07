// <copyright file="ConsolidationAdjustmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ConsolidationAdjustment"/> to the Laravel table "gl_consolidation_adjustments": the adjustments go with their run.
/// </summary>
public sealed class ConsolidationAdjustmentConfiguration : IEntityTypeConfiguration<ConsolidationAdjustment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsolidationAdjustment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_consolidation_adjustments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.RunId).IsRequired();
        _ = builder.Property(a => a.AdjustmentType).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(a => a.RelationId);
        _ = builder.Property(a => a.MemberTenantId);
        _ = builder.Property(a => a.Description).HasMaxLength(ConsolidationAdjustment.DescriptionMaxLength).IsRequired();
        _ = builder.Property(a => a.Amount).HasPrecision(18, ConsolidationRunBalance.AmountDecimals);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ConsolidationRun>().WithMany().HasForeignKey(a => a.RunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => a.TenantId);
        _ = builder.HasIndex(a => a.RunId);
    }
}

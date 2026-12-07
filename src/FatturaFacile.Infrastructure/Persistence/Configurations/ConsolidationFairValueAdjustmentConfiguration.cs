// <copyright file="ConsolidationFairValueAdjustmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ConsolidationFairValueAdjustment"/> to the Laravel table "gl_consolidation_fair_value_adjustments": the adjustments go
/// with their acquisition.
/// </summary>
public sealed class ConsolidationFairValueAdjustmentConfiguration : IEntityTypeConfiguration<ConsolidationFairValueAdjustment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsolidationFairValueAdjustment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_consolidation_fair_value_adjustments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.AcquisitionId).IsRequired();
        _ = builder.Property(a => a.AccountCode).HasMaxLength(ConsolidationGroup.CodeMaxLength).IsRequired();
        _ = builder.Property(a => a.AccountName).HasMaxLength(ConsolidationFairValueAdjustment.NameMaxLength);
        _ = builder.Property(a => a.AccountType).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(a => a.Amount).HasPrecision(18, ConsolidationAcquisition.Decimals);
        _ = builder.Property(a => a.UsefulLifeYears);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ConsolidationAcquisition>().WithMany().HasForeignKey(a => a.AcquisitionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => a.TenantId);
        _ = builder.HasIndex(a => a.AcquisitionId);
    }
}

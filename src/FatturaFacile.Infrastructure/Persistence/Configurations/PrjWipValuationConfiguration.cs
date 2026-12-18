// <copyright file="PrjWipValuationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjWipValuation"/>.</summary>
public sealed class PrjWipValuationConfiguration : IEntityTypeConfiguration<PrjWipValuation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjWipValuation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_wip_valuations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.AsOfDate);
        _ = builder.Property(e => e.PvBcws).HasPrecision(18, 4);
        _ = builder.Property(e => e.EvBcwp).HasPrecision(18, 4);
        _ = builder.Property(e => e.AcAcwp).HasPrecision(18, 4);
        _ = builder.Property(e => e.Cv).HasPrecision(18, 4);
        _ = builder.Property(e => e.Sv).HasPrecision(18, 4);
        _ = builder.Property(e => e.Cpi).HasPrecision(10, 4);
        _ = builder.Property(e => e.Spi).HasPrecision(10, 4);
        _ = builder.Property(e => e.Etc).HasPrecision(18, 4);
        _ = builder.Property(e => e.Eac).HasPrecision(18, 4);
        _ = builder.Property(e => e.PocPct).HasPrecision(8, 4);
        _ = builder.Property(e => e.AccruedWipAssetAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.DeferredRevenueLiabilityAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.OnerousContractLossProvisionAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.StandardApplied).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.TaxSchedulePayload);
        _ = builder.Property(e => e.CfoRedAlertTriggered);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.AsOfDate });
    }
}

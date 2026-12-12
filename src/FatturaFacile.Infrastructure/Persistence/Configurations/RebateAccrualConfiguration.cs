// <copyright file="RebateAccrualConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Rebates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RebateAccrual"/> to the Laravel table "rebate_accruals".
/// </summary>
public sealed class RebateAccrualConfiguration : IEntityTypeConfiguration<RebateAccrual>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RebateAccrual> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rebate_accruals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.AgreementId).IsRequired();
        _ = builder.Property(e => e.AsOf).IsRequired();
        _ = builder.Property(e => e.BaseAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.CumulativeRebate).HasPrecision(15, 2);
        _ = builder.Property(e => e.RebateAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.AppliedRatePercent).HasPrecision(9, 4);
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.SettlementId);
        _ = builder.Property(e => e.AccrualRunId);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Ignore(e => e.IsOpen);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RebateAgreement>().WithMany().HasForeignKey(e => e.AgreementId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AgreementId, e.Status });
        _ = builder.HasIndex(e => e.AccrualRunId);
        _ = builder.HasIndex(e => e.SettlementId);
        _ = builder.HasIndex(e => e.CompanyId);
    }
}

// <copyright file="RebateAccrualRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Rebates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RebateAccrualRun"/> to the Laravel table "rebate_accrual_runs".
/// </summary>
public sealed class RebateAccrualRunConfiguration : IEntityTypeConfiguration<RebateAccrualRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RebateAccrualRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rebate_accrual_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.AgreementId).IsRequired();
        _ = builder.Property(e => e.PeriodStart).IsRequired();
        _ = builder.Property(e => e.PeriodEnd).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.BaseAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.CumulativeRebate).HasPrecision(15, 2);
        _ = builder.Property(e => e.DeltaAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.ReversalJournalEntryId);
        _ = builder.Property(e => e.ReversedAt);
        _ = builder.Property(e => e.ReversalReason).HasMaxLength(RebateAccrualRun.ReasonMaxLength);
        _ = builder.Ignore(e => e.IsPosted);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RebateAgreement>().WithMany().HasForeignKey(e => e.AgreementId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AgreementId, e.Status, e.PeriodEnd });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}

// <copyright file="PrjBillingContractConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjBillingContract"/>.</summary>
public sealed class PrjBillingContractConfiguration : IEntityTypeConfiguration<PrjBillingContract>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjBillingContract> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_billing_contracts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.BillingModel).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.FiscalJurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.CurrencyCode).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ContractTotalValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.AdvancePaymentPercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.AdvancePaymentAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.AdvanceRecoupedAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.RetentionGuaranteePercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.RetentionReleaseRule).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.RetentionReleaseDate);
        _ = builder.Property(e => e.CapAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.MarkupPercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.RateCardId);
        _ = builder.Property(e => e.PrepaidHoursAllowance).HasPrecision(18, 4);
        _ = builder.Property(e => e.PrepaidAmountAllowance).HasPrecision(18, 4);
        _ = builder.Property(e => e.LowBalanceAlertThresholdPercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.LowBalanceAlertedAt);
        _ = builder.Property(e => e.Cig).HasMaxLength(10);
        _ = builder.Property(e => e.Cup).HasMaxLength(15);
        _ = builder.Property(e => e.ContractReference).HasMaxLength(100);
        _ = builder.Property(e => e.ContractDate);
        _ = builder.Property(e => e.BillingStatus).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.Version);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId });
    }
}

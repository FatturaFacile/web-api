// <copyright file="TransferPricingRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TransferPricing;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TransferPricingRun"/> to "tp_allocation_runs".</summary>
public sealed class TransferPricingRunConfiguration : IEntityTypeConfiguration<TransferPricingRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TransferPricingRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tp_allocation_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.GroupId);
        _ = builder.Property(r => r.ProviderCompanyId);
        _ = builder.Property(r => r.ProviderTenantId);
        _ = builder.Property(r => r.RunCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.PeriodStart);
        _ = builder.Property(r => r.PeriodEnd);
        _ = builder.Property(r => r.FiscalYear);
        _ = builder.Property(r => r.PeriodKind).HasMaxLength(12).IsRequired();
        _ = builder.Property(r => r.RunType).HasMaxLength(24).IsRequired();
        _ = builder.Property(r => r.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(r => r.AgreementIds).HasJsonListConversion();
        _ = builder.Property(r => r.TotalRawCosts).HasPrecision(18, 2);
        _ = builder.Property(r => r.ExcludedShareholderCosts).HasPrecision(18, 2);
        _ = builder.Property(r => r.PassthroughCosts).HasPrecision(18, 2);
        _ = builder.Property(r => r.EligibleCostBase).HasPrecision(18, 2);
        _ = builder.Property(r => r.AppliedMarkupAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.TotalRechargeAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(r => r.ExchangeRate).HasPrecision(18, 6);
        _ = builder.Property(r => r.Notes).HasMaxLength(2000);
        _ = builder.Property(r => r.ReversalReason).HasMaxLength(1000);
        _ = builder.Property(r => r.ApprovedBy);
        _ = builder.Property(r => r.ApprovedAt);
        _ = builder.Property(r => r.Version).IsConcurrencyToken();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.RunCode }).IsUnique();
        _ = builder.HasIndex(r => new { r.TenantId, r.FiscalYear, r.Status });
    }
}

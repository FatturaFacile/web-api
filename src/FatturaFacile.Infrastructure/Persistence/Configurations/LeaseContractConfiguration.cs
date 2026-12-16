// <copyright file="LeaseContractConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LeaseContract"/> to the Laravel table "lease_contracts".</summary>
public sealed class LeaseContractConfiguration : IEntityTypeConfiguration<LeaseContract>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LeaseContract> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lease_contracts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        MapTerms(builder);
        MapAccountsAndStatus(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.CommencementDate });
    }

    private static void MapTerms(EntityTypeBuilder<LeaseContract> builder)
    {
        _ = builder.Property(e => e.Number).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.LessorName).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.LessorContactId);
        _ = builder.Property(e => e.AssetClass).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AssetDescription).HasMaxLength(2000);
        _ = builder.Property(e => e.FixedAssetId);
        _ = builder.Property(e => e.AccountingStandard).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.CommencementDate);
        _ = builder.Property(e => e.TermMonths);
        _ = builder.Property(e => e.PaymentAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.PaymentFrequency).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PaymentTiming).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.EscalationType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.EscalationRatePercent).HasPrecision(9, 6);
        _ = builder.Property(e => e.IncrementalBorrowingRatePercent).HasPrecision(9, 6);
        _ = builder.Property(e => e.InitialDirectCosts).HasPrecision(18, 2);
        _ = builder.Property(e => e.IncentivesReceived).HasPrecision(18, 2);
        _ = builder.Property(e => e.PurchaseOptionPrice).HasPrecision(18, 2);
        _ = builder.Property(e => e.PurchaseOptionReasonablyCertain);
        _ = builder.Property(e => e.ExtensionMonths);
        _ = builder.Property(e => e.ExtensionReasonablyCertain);
        _ = builder.Property(e => e.UsefulLifeMonths);
        _ = builder.Property(e => e.Exemption).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.UnderlyingAssetValue).HasPrecision(18, 2);
    }

    private static void MapAccountsAndStatus(EntityTypeBuilder<LeaseContract> builder)
    {
        _ = builder.Property(e => e.RouAssetAccountId);
        _ = builder.Property(e => e.AccumulatedDepreciationAccountId);
        _ = builder.Property(e => e.LeaseLiabilityAccountId);
        _ = builder.Property(e => e.InterestExpenseAccountId);
        _ = builder.Property(e => e.DepreciationExpenseAccountId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CurrentVersionNumber);
        _ = builder.Property(e => e.ActivatedAt);
        _ = builder.Property(e => e.ActivatedBy);
        _ = builder.Property(e => e.CancelledAt);
        _ = builder.Property(e => e.CancellationReason).HasMaxLength(2000);
        _ = builder.Property(e => e.Notes).HasMaxLength(4000);
    }
}

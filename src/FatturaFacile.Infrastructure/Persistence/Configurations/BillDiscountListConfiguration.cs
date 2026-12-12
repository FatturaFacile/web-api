// <copyright file="BillDiscountListConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.BillsPortfolio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BillDiscountList"/>.
/// </summary>
public sealed class BillDiscountListConfiguration : IEntityTypeConfiguration<BillDiscountList>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BillDiscountList> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bill_discount_lists");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BankAccountId);
        _ = builder.Property(e => e.BatchNumber);
        _ = builder.Property(e => e.ListNumber).HasMaxLength(BillDiscountList.NumberMaxLength).IsRequired();
        _ = builder.Property(e => e.ListType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.PresentationDate);
        _ = builder.Property(e => e.ValueDate);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.EffectsCount);
        _ = builder.Property(e => e.TotalNominalAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.AdvancePercentage).HasPrecision(6, 2);
        _ = builder.Property(e => e.DiscountRatePercentage).HasPrecision(7, 4);
        _ = builder.Property(e => e.ValueDays);
        _ = builder.Property(e => e.AverageBankDays).HasPrecision(8, 2);
        _ = builder.Property(e => e.CommissionPercentage).HasPrecision(7, 4);
        _ = builder.Property(e => e.CommissionFixedPerEffect).HasPrecision(12, 2);
        _ = builder.Property(e => e.DiscountInterestAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.CollectionCommissionAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.BankExposureAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.NetProceedsAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.CreditedAt);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.PresentationJournalEntryId);
        _ = builder.Property(e => e.SettlementJournalEntryId);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.Discarded);
        _ = builder.HasOne<BankAccount>().WithMany().HasForeignKey(e => e.BankAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.ListNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.BankAccountId, e.Status });
    }
}

// <copyright file="BillDiscountListItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BillDiscountListItem"/>.
/// </summary>
public sealed class BillDiscountListItemConfiguration : IEntityTypeConfiguration<BillDiscountListItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BillDiscountListItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bill_discount_list_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BillDiscountListId);
        _ = builder.Property(e => e.PortfolioEffectId);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.NominalAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.ExposureAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.BankDays);
        _ = builder.Property(e => e.InterestAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.CommissionAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.NetAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.HasOne<BillDiscountList>().WithMany().HasForeignKey(e => e.BillDiscountListId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PortfolioEffect>().WithMany().HasForeignKey(e => e.PortfolioEffectId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.BillDiscountListId });
        _ = builder.HasIndex(e => new { e.TenantId, e.PortfolioEffectId });
    }
}

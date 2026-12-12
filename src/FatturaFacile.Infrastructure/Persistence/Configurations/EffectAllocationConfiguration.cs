// <copyright file="EffectAllocationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EffectAllocation"/> to the Laravel table "portfolio_effect_allocations".
/// </summary>
public sealed class EffectAllocationConfiguration : IEntityTypeConfiguration<EffectAllocation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EffectAllocation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("portfolio_effect_allocations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PortfolioEffectId);
        _ = builder.Property(e => e.Kind).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(16, 2);
        _ = builder.Property(e => e.InvoiceInstallmentId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.ApOpenItemId);
        _ = builder.Property(e => e.SupplierPaymentId);
        _ = builder.Property(e => e.ReversedAt);
        _ = builder.HasOne<PortfolioEffect>().WithMany().HasForeignKey(e => e.PortfolioEffectId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PortfolioEffectId });
        _ = builder.HasIndex(e => new { e.TenantId, e.InvoiceInstallmentId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ApOpenItemId });
    }
}

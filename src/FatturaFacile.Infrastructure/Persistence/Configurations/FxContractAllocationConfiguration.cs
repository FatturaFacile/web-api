// <copyright file="FxContractAllocationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxContractAllocation"/> to the Laravel table "fxh_contract_allocations".</summary>
public sealed class FxContractAllocationConfiguration : IEntityTypeConfiguration<FxContractAllocation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxContractAllocation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_contract_allocations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContractId);
        _ = builder.Property(e => e.ItemType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.ItemReference).HasMaxLength(60);
        _ = builder.Property(e => e.ItemCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ItemDueDate);
        _ = builder.Property(e => e.AllocatedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.AllocatedNotional).HasPrecision(18, 2);
        _ = builder.Property(e => e.LockedRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.SettledAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.SettlementDate);
        _ = builder.Property(e => e.SettlementSpotRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.HedgedValueReporting).HasPrecision(18, 2);
        _ = builder.Property(e => e.UnhedgedValueReporting).HasPrecision(18, 2);
        _ = builder.Property(e => e.RealizedResult).HasPrecision(18, 2);
        _ = builder.HasOne<FxDerivativeContract>().WithMany().HasForeignKey(e => e.ContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.ContractId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ItemType, e.ItemId });
    }
}

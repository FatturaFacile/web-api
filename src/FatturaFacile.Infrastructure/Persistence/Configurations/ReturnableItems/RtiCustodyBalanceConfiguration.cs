// <copyright file="RtiCustodyBalanceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ReturnableItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ReturnableItems;

/// <summary>
/// Mapping of <see cref="RtiCustodyBalance"/>.
/// </summary>
public sealed class RtiCustodyBalanceConfiguration : IEntityTypeConfiguration<RtiCustodyBalance>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RtiCustodyBalance> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rti_customer_custody_balances");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CounterpartyType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.QuantityInCustody).HasPrecision(14, 3);
        _ = builder.Property(e => e.OverdueQuantity).HasPrecision(14, 3);
        _ = builder.Property(e => e.AccruedUnbilledDemurrage).HasPrecision(14, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.CounterpartyType, e.CounterpartyId, e.ContainerTypeId }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

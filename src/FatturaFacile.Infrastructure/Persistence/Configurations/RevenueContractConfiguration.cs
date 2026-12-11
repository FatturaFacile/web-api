// <copyright file="RevenueContractConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RevenueContract"/> to the Laravel table "sub_revenue_contracts".
/// </summary>
public sealed class RevenueContractConfiguration : IEntityTypeConfiguration<RevenueContract>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RevenueContract> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_revenue_contracts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ContractNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.SubscriptionId).IsRequired();
        _ = builder.Property(e => e.TotalTransactionPrice).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.InceptionDate);
        _ = builder.Property(e => e.TerminationDate);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Subscription>().WithMany().HasForeignKey(e => e.SubscriptionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.SubscriptionId).IsUnique();
    }
}

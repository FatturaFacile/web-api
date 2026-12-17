// <copyright file="ProductionWipTransactionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ProductionWipTransaction"/>.</summary>
public sealed class ProductionWipTransactionConfiguration : IEntityTypeConfiguration<ProductionWipTransaction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProductionWipTransaction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_wip_transactions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TransactionType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SourceType).HasMaxLength(100).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderId });
    }
}

// <copyright file="IntercompanyNettingItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyNettingItem"/>.
/// </summary>
public sealed class IntercompanyNettingItemConfiguration : IEntityTypeConfiguration<IntercompanyNettingItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IntercompanyNettingItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.ToTable("ic_netting_items");
        _ = builder.Property(e => e.Side).HasMaxLength(1);
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(255);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.OpenAmount).HasPrecision(20, 4);
        _ = builder.Property(e => e.AppliedAmount).HasPrecision(20, 4);
        _ = builder.Property(e => e.FxRate).HasPrecision(20, 8);
        _ = builder.Property(e => e.Variance).HasPrecision(20, 4);
        _ = builder.HasIndex(e => e.NettingRunId);
        _ = builder.HasIndex(e => e.TransactionId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

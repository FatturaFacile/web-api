// <copyright file="TaxEngineRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxEngineRule"/> to the tax_engine_determination_rules table.</summary>
public sealed class TaxEngineRuleConfiguration : IEntityTypeConfiguration<TaxEngineRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxEngineRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tax_engine_determination_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Key).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.SellerCountry).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.ShipFromCountry).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.ShipToCountry).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.BuyerType).HasMaxLength(40);
        _ = builder.Property(e => e.ProductGroup).HasMaxLength(40);
        _ = builder.Property(e => e.RequiresOssExceeded);
        _ = builder.Property(e => e.RequiresMailOrderExceeded);
        _ = builder.Property(e => e.RequiresValidVies);
        _ = builder.Property(e => e.MaxConsignmentValueEur).HasPrecision(14, 2);
        _ = builder.Property(e => e.VatCode).HasMaxLength(40);
        _ = builder.Property(e => e.RateResolution).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Regime).HasMaxLength(20);
        _ = builder.Property(e => e.Flags).IsRequired();
        _ = builder.Property(e => e.Names).IsRequired();
        _ = builder.Property(e => e.Explanations).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Key }).IsUnique();
        _ = builder.HasIndex(e => new { e.IsActive, e.Priority });
    }
}

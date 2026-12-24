// <copyright file="TaxEngineTransactionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxEngineTransaction"/> to the tax_engine_cross_border_transactions table.</summary>
public sealed class TaxEngineTransactionConfiguration : IEntityTypeConfiguration<TaxEngineTransaction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxEngineTransaction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tax_engine_cross_border_transactions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.DocumentType).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.TransactionDate);
        _ = builder.Property(e => e.SupplyDate);
        _ = builder.Property(e => e.SellerCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.ShipToCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.BuyerType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ProductGroup).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Regime).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.VatCode).HasMaxLength(40);
        _ = builder.Property(e => e.TaxCategory).HasMaxLength(20);
        _ = builder.Property(e => e.SdiNaturaCode).HasMaxLength(10);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.NetAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.NetAmountEur).HasPrecision(14, 2);
        _ = builder.Property(e => e.NetAmountChf).HasPrecision(14, 2);
        _ = builder.Property(e => e.VatRate).HasPrecision(6, 3);
        _ = builder.Property(e => e.VatAmountEur).HasPrecision(14, 2);
        _ = builder.Property(e => e.LipeExcluded);
        _ = builder.Property(e => e.OssReturnId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplyDate });
        _ = builder.HasIndex(e => e.OssReturnId);
    }
}

// <copyright file="DownPaymentChainConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DownPaymentChain"/> to the Laravel table "down_payment_chains".
/// </summary>
public sealed class DownPaymentChainConfiguration : IEntityTypeConfiguration<DownPaymentChain>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DownPaymentChain> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("down_payment_chains");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ChainNumber).HasMaxLength(DownPaymentChain.NumberMaxLength).IsRequired();
        _ = builder.Property(e => e.SourceType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SourceId).IsRequired();
        _ = builder.Property(e => e.SourceNumber).HasMaxLength(60);
        _ = builder.Property(e => e.SalesOrderId);
        _ = builder.Property(e => e.CustomerId).IsRequired();
        _ = builder.Property(e => e.CustomerName).HasMaxLength(200);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.TotalContractNet).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalContractVat).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalContractGross).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalEarnestDepositsHeld).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalSecurityDepositsHeld).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalAdvanceInvoicedNet).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalAdvanceInvoicedVat).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalAdvanceInvoicedGross).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalCreditedAdvancesGross).HasPrecision(18, 2);
        _ = builder.Property(e => e.ResidualOrderGross).HasPrecision(18, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.VatBasesJson);
        _ = builder.Property(e => e.SupplyLinesJson);
        _ = builder.Property(e => e.FinalInvoiceId);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ChainNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceType, e.SourceId });
        _ = builder.HasIndex(e => e.CustomerId);
        _ = builder.HasIndex(e => e.Status);
    }
}

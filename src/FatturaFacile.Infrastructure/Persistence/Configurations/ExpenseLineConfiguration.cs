// <copyright file="ExpenseLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExpenseLine"/> to the exm_lines table.</summary>
public sealed class ExpenseLineConfiguration : IEntityTypeConfiguration<ExpenseLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExpenseLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exm_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ExpenseReportId);
        _ = builder.Property(e => e.ExpenseDate);
        _ = builder.Property(e => e.CategoryId);
        _ = builder.Property(e => e.MerchantName).HasMaxLength(200);
        _ = builder.Property(e => e.MerchantTaxId).HasMaxLength(40);
        _ = builder.Property(e => e.Description).HasMaxLength(500);
        _ = builder.Property(e => e.OriginalAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.OriginalCurrency).HasMaxLength(3);
        _ = builder.Property(e => e.ExchangeRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.ExchangeRateDate);
        _ = builder.Property(e => e.AmountInBaseCurrency).HasPrecision(15, 2);
        _ = builder.Property(e => e.VatRate).HasPrecision(7, 4);
        _ = builder.Property(e => e.VatAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.VatRecoverableAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.PaymentMethod).HasMaxLength(30);
        _ = builder.Property(e => e.CorporateCardTransactionId);
        _ = builder.Property(e => e.IsTraceablePayment);
        _ = builder.Property(e => e.IsTaxableBenefit);
        _ = builder.Property(e => e.IsReimbursable);
        _ = builder.Property(e => e.PolicyViolationsJson);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.BillableToCustomer);
        _ = builder.Property(e => e.ReceiptId);
        _ = builder.Property(e => e.ReceiptDocumentId);
        _ = builder.Property(e => e.ReceiptSha256).HasMaxLength(64);
        _ = builder.Property(e => e.NormalizedMerchant).HasMaxLength(200);
        _ = builder.HasIndex(e => e.ExpenseReportId);
        _ = builder.HasIndex(e => e.CorporateCardTransactionId);
        _ = builder.HasIndex(e => new { e.TenantId, e.ReceiptSha256 });
    }
}

// <copyright file="PrjExpenseItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjExpenseItem"/>.</summary>
public sealed class PrjExpenseItemConfiguration : IEntityTypeConfiguration<PrjExpenseItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjExpenseItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_expense_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ExpenseReportId);
        _ = builder.Property(e => e.ExpenseDate);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.WbsNodeId);
        _ = builder.Property(e => e.CategoryCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ExchangeRate).HasPrecision(18, 6);
        _ = builder.Property(e => e.VatRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.VatAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.IsBillable);
        _ = builder.Property(e => e.IsReimbursable);
        _ = builder.Property(e => e.MileageKm).HasPrecision(18, 2);
        _ = builder.Property(e => e.MileageRate).HasPrecision(18, 4);
        _ = builder.Property(e => e.ReceiptPath).HasMaxLength(500);
        _ = builder.Property(e => e.ReceiptOriginalName).HasMaxLength(255);
        _ = builder.Property(e => e.BillingStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ProjectCostEntryId);
        _ = builder.HasIndex(e => new { e.TenantId, e.ExpenseReportId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.BillingStatus });
    }
}

// <copyright file="ExpensePayoutConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExpensePayout"/> to the exm_payouts table.</summary>
public sealed class ExpensePayoutConfiguration : IEntityTypeConfiguration<ExpensePayout>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExpensePayout> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exm_payouts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ExpenseReportId);
        _ = builder.Property(e => e.Channel).HasMaxLength(20);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.MessageId).HasMaxLength(60);
        _ = builder.Property(e => e.TotalAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TaxableAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ExemptAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.ExecutionDate);
        _ = builder.Property(e => e.FileName).HasMaxLength(255);
        _ = builder.Property(e => e.Disk).HasMaxLength(30);
        _ = builder.Property(e => e.Path).HasMaxLength(500);
        _ = builder.Property(e => e.PayloadJson);
        _ = builder.HasIndex(e => e.ExpenseReportId);
    }
}

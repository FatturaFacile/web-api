// <copyright file="ExpenseCategoryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExpenseCategory"/> to the exm_categories table.</summary>
public sealed class ExpenseCategoryConfiguration : IEntityTypeConfiguration<ExpenseCategory>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExpenseCategory> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exm_categories");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(60);
        _ = builder.Property(e => e.Name).HasMaxLength(160);
        _ = builder.Property(e => e.IsMeal);
        _ = builder.Property(e => e.IsLodging);
        _ = builder.Property(e => e.IsTransport);
        _ = builder.Property(e => e.IsMileage);
        _ = builder.Property(e => e.VatRecoverable);
        _ = builder.Property(e => e.RequiresReceipt);
        _ = builder.Property(e => e.DefaultGlAccountCode).HasMaxLength(20);
        _ = builder.Property(e => e.DefaultVatCode).HasMaxLength(20);
        _ = builder.Property(e => e.DefaultVatRate).HasPrecision(7, 4);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
    }
}

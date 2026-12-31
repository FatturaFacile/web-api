// <copyright file="HealthExpenseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HealthExpenses;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="HealthExpense"/> to the health_expenses table.</summary>
public sealed class HealthExpenseConfiguration : IEntityTypeConfiguration<HealthExpense>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<HealthExpense> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("health_expenses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.DocumentKind).HasMaxLength(1).IsRequired();
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.IssueDate);
        _ = builder.Property(e => e.PaymentDate);
        _ = builder.Property(e => e.IsAdvancePayment);
        _ = builder.Property(e => e.ExpenseType).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.ExpenseFlag).HasMaxLength(1);
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.VatNature).HasMaxLength(4);
        _ = builder.Property(e => e.DeviceNumber).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.PatientFiscalCodeProtected);
        _ = builder.Property(e => e.PatientOpposition);
        _ = builder.Property(e => e.PaymentTraceable);
        _ = builder.Property(e => e.Operation).HasMaxLength(1).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.DocumentType, e.DocumentId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.PaymentDate });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

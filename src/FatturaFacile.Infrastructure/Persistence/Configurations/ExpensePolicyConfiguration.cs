// <copyright file="ExpensePolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExpensePolicy"/> to the exm_policies table.</summary>
public sealed class ExpensePolicyConfiguration : IEntityTypeConfiguration<ExpensePolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExpensePolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exm_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(60);
        _ = builder.Property(e => e.Name).HasMaxLength(200);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.DuplicateDetection);
        _ = builder.Property(e => e.BlockNonTraceable);
        _ = builder.Property(e => e.ReceiptThreshold).HasPrecision(15, 2);
        _ = builder.Property(e => e.MileageRatePerKm).HasPrecision(10, 4);
        _ = builder.Property(e => e.PerDiemDailyLimit).HasPrecision(15, 2);
        _ = builder.Property(e => e.MaxAgeDays);
        _ = builder.HasIndex(e => new { e.TenantId, e.Jurisdiction });
    }
}

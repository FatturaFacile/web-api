// <copyright file="SupplierScorecardConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SupplierScorecard"/> to "supplier_scorecards".
/// </summary>
public sealed class SupplierScorecardConfiguration : IEntityTypeConfiguration<SupplierScorecard>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierScorecard> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_scorecards");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.CompanyId);
        _ = builder.Property(s => s.SupplierId).IsRequired();
        _ = builder.Property(s => s.Year);
        _ = builder.Property(s => s.Quarter);
        _ = builder.Property(s => s.OtifPercentage).HasPrecision(5, 2);
        _ = builder.Property(s => s.DefectPpm);
        _ = builder.Property(s => s.CostSavingsAmount).HasPrecision(18, 2);
        _ = builder.Property(s => s.ComplianceScore).HasPrecision(5, 2);
        _ = builder.Property(s => s.RiskLevel).HasMaxLength(16).IsRequired();
        _ = builder.Property(s => s.IsAvlActive);
        _ = builder.Property(s => s.ScorecardData).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(s => s.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Supplier>().WithMany().HasForeignKey(s => s.SupplierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.TenantId, s.SupplierId, s.Year, s.Quarter }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

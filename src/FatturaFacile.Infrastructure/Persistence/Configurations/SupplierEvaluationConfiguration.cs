// <copyright file="SupplierEvaluationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SupplierEvaluation"/> to "supplier_evaluations".
/// </summary>
public sealed class SupplierEvaluationConfiguration : IEntityTypeConfiguration<SupplierEvaluation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierEvaluation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_evaluations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.SupplierId).IsRequired();
        _ = builder.Property(e => e.EvaluatorUserId).IsRequired();
        _ = builder.Property(e => e.EvaluationPeriodStart);
        _ = builder.Property(e => e.EvaluationPeriodEnd);
        _ = builder.Property(e => e.OnTimeDeliveryRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.QualityAcceptanceRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.PriceCompetitivenessScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.OverallRating).HasMaxLength(1).IsRequired();
        _ = builder.Property(e => e.IsApprovedVendor);
        _ = builder.Property(e => e.Comments);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Supplier>().WithMany().HasForeignKey(e => e.SupplierId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.SupplierId, e.EvaluationPeriodEnd });
    }
}

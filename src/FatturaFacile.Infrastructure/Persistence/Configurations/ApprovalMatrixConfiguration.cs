// <copyright file="ApprovalMatrixConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of the approval matrices (of purchase orders, requisitions and supplier invoices).
/// </summary>
public sealed class ApprovalMatrixConfiguration : IEntityTypeConfiguration<ApprovalMatrix>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ApprovalMatrix> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("approval_matrixes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(m => m.TenantId);
        _ = builder.Property(m => m.Code).HasMaxLength(ApprovalMatrix.TextMaxLength).IsRequired();
        _ = builder.Property(m => m.Name).HasMaxLength(ApprovalMatrix.TextMaxLength).IsRequired();
        _ = builder.Property(m => m.TargetEntityType).HasMaxLength(ApprovalMatrix.TextMaxLength).IsRequired();
        _ = builder.Property(m => m.IsActive);
        _ = builder.Property(m => m.Priority);
        _ = builder.Property(m => m.Currency).HasMaxLength(3);
        _ = builder.Property(m => m.AutoApproveBelow).HasPrecision(18, 4);
        _ = builder.Property(m => m.IsDefault);
        _ = builder.Property(m => m.FallbackApproverType).HasMaxLength(50);
        _ = builder.Property(m => m.FallbackApproverValue).HasMaxLength(ApprovalMatrix.TextMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(m => m.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(m => new { m.TenantId, m.TargetEntityType, m.IsActive });
        _ = builder.HasIndex(m => m.Code);
    }
}

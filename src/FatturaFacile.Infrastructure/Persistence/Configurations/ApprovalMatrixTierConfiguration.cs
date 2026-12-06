// <copyright file="ApprovalMatrixTierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of the levels of the approval matrices.
/// </summary>
public sealed class ApprovalMatrixTierConfiguration : IEntityTypeConfiguration<ApprovalMatrixTier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ApprovalMatrixTier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("approval_matrix_tiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.ApprovalMatrixId).IsRequired();
        _ = builder.Property(t => t.TierLevel);
        _ = builder.Property(t => t.ApproverType).HasMaxLength(50).IsRequired();
        _ = builder.Property(t => t.ApproverValue).HasMaxLength(ApprovalMatrixTier.ApproverValueMaxLength).IsRequired();
        _ = builder.Property(t => t.ApprovalType).HasMaxLength(50).IsRequired();
        _ = builder.Property(t => t.ThresholdMin).HasPrecision(18, 4);
        _ = builder.Property(t => t.ThresholdMax).HasPrecision(18, 4);
        _ = builder.Property(t => t.ThresholdMinInclusive);
        _ = builder.Property(t => t.Currency).HasMaxLength(ApprovalMatrixTier.CurrencyLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ApprovalMatrix>().WithMany().HasForeignKey(t => t.ApprovalMatrixId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => new { t.ApprovalMatrixId, t.TierLevel });
    }
}

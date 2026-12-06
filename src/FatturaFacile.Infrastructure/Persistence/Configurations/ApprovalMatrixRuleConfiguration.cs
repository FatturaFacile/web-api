// <copyright file="ApprovalMatrixRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of the conditions of the approval matrices.
/// </summary>
public sealed class ApprovalMatrixRuleConfiguration : IEntityTypeConfiguration<ApprovalMatrixRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ApprovalMatrixRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("approval_matrix_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.ApprovalMatrixId).IsRequired();
        _ = builder.Property(r => r.FieldName).HasMaxLength(ApprovalMatrixRule.TextMaxLength).IsRequired();
        _ = builder.Property(r => r.Operator).HasMaxLength(ApprovalMatrixRule.TextMaxLength).IsRequired();
        _ = builder.Property(r => r.ValueString);
        _ = builder.Property(r => r.ValueNumeric).HasPrecision(18, 4);
        _ = builder.Property(r => r.ValueJson);
        _ = builder.Property(r => r.CostCenterId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ApprovalMatrix>().WithMany().HasForeignKey(r => r.ApprovalMatrixId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => r.ApprovalMatrixId);
    }
}

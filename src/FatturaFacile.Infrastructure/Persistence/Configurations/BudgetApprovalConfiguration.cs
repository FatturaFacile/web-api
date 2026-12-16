// <copyright file="BudgetApprovalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BudgetApproval"/> to the Laravel table "budget_approvals".</summary>
public sealed class BudgetApprovalConfiguration : IEntityTypeConfiguration<BudgetApproval>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BudgetApproval> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("budget_approvals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.VersionId);
        _ = builder.Property(e => e.Action).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.FromStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ToStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Comment).HasMaxLength(1000);
        _ = builder.HasOne<BudgetVersion>().WithMany().HasForeignKey(e => e.VersionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.VersionId, e.CreatedAt });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

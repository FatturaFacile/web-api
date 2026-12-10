// <copyright file="MarginPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="MarginPolicy"/> to "margin_policies". The scoped record has no foreign key: it is a category, a product
/// or a price list depending on the scope.
/// </summary>
public sealed class MarginPolicyConfiguration : IEntityTypeConfiguration<MarginPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MarginPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("margin_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.Scope).HasMaxLength(20).IsRequired();
        _ = builder.Property(p => p.ScopeId);
        _ = builder.Property(p => p.MinMarginPercent).HasPrecision(7, 2);
        _ = builder.Property(p => p.CostBasis).HasMaxLength(30).IsRequired();
        _ = builder.Property(p => p.BlockOnViolation);
        _ = builder.Property(p => p.RequiresApprovalRole).HasMaxLength(MarginPolicy.RoleMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.TenantId, p.Scope, p.ScopeId });
    }
}

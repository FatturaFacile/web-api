// <copyright file="DiscountPolicyRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DiscountPolicyRule"/> to "discount_policy_rules". The product and the customer group have no foreign key:
/// those tables are owned by other slices.
/// </summary>
public sealed class DiscountPolicyRuleConfiguration : IEntityTypeConfiguration<DiscountPolicyRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DiscountPolicyRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("discount_policy_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.DiscountPolicyId).IsRequired();
        _ = builder.Property(r => r.ProductId);
        _ = builder.Property(r => r.CustomerGroupId);
        _ = builder.Property(r => r.ContactId);
        _ = builder.Property(r => r.MinThreshold).HasPrecision(18, 2);
        _ = builder.Property(r => r.DiscountPercent).HasPrecision(5, 2);
        _ = builder.Property(r => r.DiscountFixedAmount).HasPrecision(18, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DiscountPolicy>().WithMany().HasForeignKey(r => r.DiscountPolicyId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => r.DiscountPolicyId);
    }
}

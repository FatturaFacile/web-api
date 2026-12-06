// <copyright file="DiscountPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DiscountPolicy"/> to "discount_policies". Deleting the customer a policy is limited to deletes the policy.
/// </summary>
public sealed class DiscountPolicyConfiguration : IEntityTypeConfiguration<DiscountPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DiscountPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("discount_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.Code).HasMaxLength(DiscountPolicy.CodeMaxLength).IsRequired();
        _ = builder.Property(p => p.Name).HasMaxLength(DiscountPolicy.NameMaxLength).IsRequired();
        _ = builder.Property(p => p.DiscountType).HasMaxLength(20).IsRequired();
        _ = builder.Property(p => p.Value).HasPrecision(18, 4);
        _ = builder.Property(p => p.MinOrderAmount).HasPrecision(18, 2);
        _ = builder.Property(p => p.MinQuantity).HasPrecision(18, 4);
        _ = builder.Property(p => p.ValidFrom);
        _ = builder.Property(p => p.ValidTo);
        _ = builder.Property(p => p.IsActive);
        _ = builder.Property(p => p.Priority);
        _ = builder.Property(p => p.IsStackable);
        _ = builder.Property(p => p.AutoApply);
        _ = builder.Property(p => p.ContactId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(p => p.ContactId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => p.Code);
        _ = builder.HasIndex(p => new { p.TenantId, p.IsActive });
    }
}

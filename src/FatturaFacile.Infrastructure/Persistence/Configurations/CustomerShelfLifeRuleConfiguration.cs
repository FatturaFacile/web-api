// <copyright file="CustomerShelfLifeRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CustomerShelfLifeRule"/> to "customer_shelf_life_rules".
/// </summary>
public sealed class CustomerShelfLifeRuleConfiguration : IEntityTypeConfiguration<CustomerShelfLifeRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomerShelfLifeRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customer_shelf_life_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.CustomerId);
        _ = builder.Property(r => r.SalesChannel).HasMaxLength(20);
        _ = builder.Property(r => r.StockItemId);
        _ = builder.Property(r => r.StockItemCategoryId);
        _ = builder.Property(r => r.MinResidualDays);
        _ = builder.Property(r => r.MinResidualPercent).HasPrecision(5, 2);
        _ = builder.Property(r => r.EnforcementMode).HasMaxLength(30).IsRequired();
        _ = builder.Property(r => r.ReferenceDateType).HasMaxLength(30).IsRequired();
        _ = builder.Property(r => r.Priority);
        _ = builder.Property(r => r.IsActive);
        _ = builder.Property(r => r.Notes).HasMaxLength(CustomerShelfLifeRule.NotesMaxLength);
        _ = builder.Ignore(r => r.SpecificityTier);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(r => r.CustomerId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(r => r.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItemCategory>().WithMany().HasForeignKey(r => r.StockItemCategoryId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.CustomerId });
        _ = builder.HasIndex(r => new { r.TenantId, r.SalesChannel });
    }
}

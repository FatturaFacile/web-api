// <copyright file="SupplierCostRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SupplierCostRule"/> to "supplier_cost_rules". The cost account has no foreign key: the chart of accounts
/// is not part of this API yet.
/// </summary>
public sealed class SupplierCostRuleConfiguration : IEntityTypeConfiguration<SupplierCostRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierCostRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_cost_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.SupplierId).IsRequired();
        _ = builder.Property(r => r.Keyword).HasMaxLength(SupplierCostRule.KeywordMaxLength);
        _ = builder.Property(r => r.CostAccountId).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(r => r.SupplierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => r.SupplierId);
    }
}

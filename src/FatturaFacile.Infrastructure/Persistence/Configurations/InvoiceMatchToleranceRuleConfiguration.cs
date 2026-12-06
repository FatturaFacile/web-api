// <copyright file="InvoiceMatchToleranceRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the tolerance rules of the invoice matching to "invoice_match_tolerance_rules".
/// </summary>
public sealed class InvoiceMatchToleranceRuleConfiguration : IEntityTypeConfiguration<InvoiceMatchToleranceRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InvoiceMatchToleranceRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("invoice_match_tolerance_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.Name).HasMaxLength(InvoiceMatchToleranceRule.NameMaxLength).IsRequired();
        _ = builder.Property(r => r.Scope).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.SupplierId);
        _ = builder.Property(r => r.ItemCategory).HasMaxLength(InvoiceMatchToleranceRule.CategoryMaxLength);
        _ = builder.Property(r => r.MatchType).HasMaxLength(10);
        _ = builder.Property(r => r.Priority);
        _ = builder.Property(r => r.PriceTolerancePercent).HasPrecision(5, 2);
        _ = builder.Property(r => r.PriceToleranceAmount).HasPrecision(15, 2);
        _ = builder.Property(r => r.QuantityTolerancePercent).HasPrecision(5, 2);
        _ = builder.Property(r => r.QuantityToleranceAmount).HasPrecision(15, 4);
        _ = builder.Property(r => r.Currency).HasMaxLength(3);
        _ = builder.Property(r => r.IsActive);
        _ = builder.Property(r => r.Notes);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => r.SupplierId);
        _ = builder.HasIndex(r => r.ItemCategory);
        _ = builder.HasIndex(r => new { r.TenantId, r.Scope, r.IsActive });
    }
}

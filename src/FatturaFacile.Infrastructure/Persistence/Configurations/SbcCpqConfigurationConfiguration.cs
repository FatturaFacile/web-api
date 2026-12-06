// <copyright file="SbcCpqConfigurationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcCpqConfiguration"/> to "sbc_cpq_configurations". The tenant cascades on delete.
/// </summary>
public sealed class SbcCpqConfigurationConfiguration : IEntityTypeConfiguration<SbcCpqConfiguration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcCpqConfiguration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_cpq_configurations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.DossierId).HasColumnName("dossier_id");
        _ = builder.Property(e => e.QuoteId).HasColumnName("quote_id");
        _ = builder.Property(e => e.ConfigurationCode).HasColumnName("configuration_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ProductFamily).HasColumnName("product_family").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.SelectedOptions).HasColumnName("selected_options");
        _ = builder.Property(e => e.CompatibilityRulesEvaluated).HasColumnName("compatibility_rules_evaluated");
        _ = builder.Property(e => e.HasConstraintConflict).HasColumnName("has_constraint_conflict");
        _ = builder.Property(e => e.ConflictMessages).HasColumnName("conflict_messages");
        _ = builder.Property(e => e.SuperBomItems).HasColumnName("super_bom_items");
        _ = builder.Property(e => e.RoutingOperations).HasColumnName("routing_operations");
        _ = builder.Property(e => e.TotalBomCost).HasColumnName("total_bom_cost").HasPrecision(18, 2);
        _ = builder.Property(e => e.ConfiguredListPrice).HasColumnName("configured_list_price").HasPrecision(18, 2);
        _ = builder.Property(e => e.NetConfiguredPrice).HasColumnName("net_configured_price").HasPrecision(18, 2);
        _ = builder.Property(e => e.CalculatedMarginPct).HasColumnName("calculated_margin_pct").HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Status).HasColumnName("status").HasMaxLength(255).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}

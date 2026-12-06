// <copyright file="LandedCostConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the landed cost documents of the procurement module.
/// </summary>
public sealed class LandedCostConfiguration : IEntityTypeConfiguration<LandedCost>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LandedCost> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("procurement_landed_costs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.CompanyId);
        _ = builder.Property(c => c.LandedCostNumber).HasMaxLength(255).IsRequired();
        _ = builder.Property(c => c.CostType).HasMaxLength(255).IsRequired();
        _ = builder.Property(c => c.AllocationMethod).HasMaxLength(255).IsRequired();
        _ = builder.Property(c => c.Status).HasMaxLength(255).IsRequired();
        _ = builder.Property(c => c.Amount).HasPrecision(18, 2);
        _ = builder.Property(c => c.Currency).HasMaxLength(255).IsRequired();
        _ = builder.Property(c => c.PassiveInvoiceId);
        _ = builder.Property(c => c.SupplierId);
        _ = builder.Property(c => c.CostDate);
        _ = builder.Property(c => c.Description).HasMaxLength(LandedCost.DescriptionMaxLength);
        _ = builder.Property(c => c.PostedAt);
        _ = builder.Property(c => c.JournalEntryId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(c => c.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(c => c.Status);
        _ = builder.HasIndex(c => c.CompanyId);
    }
}

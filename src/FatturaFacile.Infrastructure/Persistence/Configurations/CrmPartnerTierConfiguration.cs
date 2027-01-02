// <copyright file="CrmPartnerTierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmPartnerTier"/> to "crm_partner_tiers".</summary>
public sealed class CrmPartnerTierConfiguration : IEntityTypeConfiguration<CrmPartnerTier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmPartnerTier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_partner_tiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.MinAnnualRevenue).HasPrecision(15, 2);
        _ = builder.Property(e => e.DiscountPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.MdfPercent).HasPrecision(5, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

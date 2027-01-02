// <copyright file="CrmCampaignConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmCampaign"/> to "crm_campaigns".</summary>
public sealed class CrmCampaignConfiguration : IEntityTypeConfiguration<CrmCampaign>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmCampaign> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_campaigns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.BudgetedCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.ActualCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.ExpectedRevenue).HasPrecision(15, 2);
        _ = builder.Property(e => e.ActualRevenue).HasPrecision(15, 2);
        _ = builder.Property(e => e.UtmSource).HasMaxLength(100);
        _ = builder.Property(e => e.UtmMedium).HasMaxLength(100);
        _ = builder.Property(e => e.UtmCampaign).HasMaxLength(100);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

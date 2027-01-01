// <copyright file="CrmSalesQuotaConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmSalesQuota"/> to "crm_sales_quotas".</summary>
public sealed class CrmSalesQuotaConfiguration : IEntityTypeConfiguration<CrmSalesQuota>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmSalesQuota> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_sales_quotas");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TargetAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.PeriodStart });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmSalesTerritory>().WithMany().HasForeignKey(e => e.TerritoryId).OnDelete(DeleteBehavior.SetNull);
    }
}

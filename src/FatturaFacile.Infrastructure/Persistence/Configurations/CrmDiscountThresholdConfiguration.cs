// <copyright file="CrmDiscountThresholdConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmDiscountThreshold"/> to "crm_discount_thresholds".</summary>
public sealed class CrmDiscountThresholdConfiguration : IEntityTypeConfiguration<CrmDiscountThreshold>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmDiscountThreshold> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_discount_thresholds");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.FromDiscountPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.ApproverRole).HasMaxLength(30).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.FromDiscountPercent });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

// <copyright file="ResponsibilityCenterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ResponsibilityCenters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ResponsibilityCenter"/> to "rc_responsibility_centers".</summary>
public sealed class ResponsibilityCenterConfiguration : IEntityTypeConfiguration<ResponsibilityCenter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ResponsibilityCenter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rc_responsibility_centers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.ParentId);
        _ = builder.Property(c => c.CompanyId);
        _ = builder.Property(c => c.AnalyticalCostCenterId);
        _ = builder.Property(c => c.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(c => c.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(c => c.Description).HasMaxLength(5000);
        _ = builder.Property(c => c.CenterType).HasMaxLength(16).IsRequired();
        _ = builder.Property(c => c.ManagerUserId);
        _ = builder.Property(c => c.ManagerName).HasMaxLength(160);
        _ = builder.Property(c => c.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(c => c.InvestedCapital).HasPrecision(18, 2);
        _ = builder.Property(c => c.InternalTransferPricingRule).HasMaxLength(16).IsRequired();
        _ = builder.Property(c => c.InternalMarkupPct).HasPrecision(9, 4);
        _ = builder.Property(c => c.IsActive);
        _ = builder.Property(c => c.ValidFrom);
        _ = builder.Property(c => c.ValidTo);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);

        // The code is unique among the live rows only, which the handler checks: a deleted code can be used again.
        _ = builder.HasIndex(c => new { c.TenantId, c.Code });
    }
}

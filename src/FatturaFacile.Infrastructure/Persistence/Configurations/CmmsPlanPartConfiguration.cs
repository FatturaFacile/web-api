// <copyright file="CmmsPlanPartConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CmmsPlanPart"/>.</summary>
public sealed class CmmsPlanPartConfiguration : IEntityTypeConfiguration<CmmsPlanPart>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CmmsPlanPart> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cmms_plan_parts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PlanId).IsRequired();
        _ = builder.Property(e => e.ProductId).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(14, 4);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<MaintenancePlan>().WithMany().HasForeignKey(e => e.PlanId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PlanId });
    }
}

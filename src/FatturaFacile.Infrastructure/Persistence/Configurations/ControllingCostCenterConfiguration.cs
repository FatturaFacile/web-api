// <copyright file="ControllingCostCenterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ControllingCostCenter"/> to the Laravel table "analytical_cost_centers".</summary>
public sealed class ControllingCostCenterConfiguration : IEntityTypeConfiguration<ControllingCostCenter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ControllingCostCenter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("analytical_cost_centers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ParentId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.CenterType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.ResponsibleUserId);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.HasIndex(e => e.ParentId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

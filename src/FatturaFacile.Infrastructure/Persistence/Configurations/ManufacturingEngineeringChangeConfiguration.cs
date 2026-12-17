// <copyright file="ManufacturingEngineeringChangeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingEngineeringChange"/>.</summary>
public sealed class ManufacturingEngineeringChangeConfiguration : IEntityTypeConfiguration<ManufacturingEngineeringChange>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingEngineeringChange> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_engineering_change_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EcoNumber).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Reason).HasMaxLength(5000).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.ChangeType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.BomId);
        _ = builder.Property(e => e.ResultingBomId);
        _ = builder.Property(e => e.EffectiveDate);
        _ = builder.Property(e => e.RequestedBy);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.RejectedBy);
        _ = builder.Property(e => e.RejectedAt);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(1000);
        _ = builder.Property(e => e.ImplementedAt);
        _ = builder.Property(e => e.ChangePayload).IsRequired();
        _ = builder.Property(e => e.DiffPayload);
        _ = builder.HasIndex(e => new { e.TenantId, e.EcoNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}

// <copyright file="ChangeOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Plm;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ChangeOrder"/> to plm_change_orders.</summary>
public sealed class ChangeOrderConfiguration : IEntityTypeConfiguration<ChangeOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChangeOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("plm_change_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Reason).HasMaxLength(5000).IsRequired();
        _ = builder.Property(e => e.ChangeType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Priority).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.WorkflowStage).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ChangeReason).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.IsSafetyImmediateCutover);
        _ = builder.Property(e => e.ExistingStockDispositionRule).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.EffectiveDateOrLotCutover).HasMaxLength(120);
        _ = builder.Property(e => e.LotSerialCutoverCode).HasMaxLength(80);
        _ = builder.Property(e => e.EcnNumber).HasMaxLength(40);
        _ = builder.Property(e => e.EcnReleasedAt);
        _ = builder.Property(e => e.CutoverSummaryJson);
        _ = builder.Property(e => e.RequestedBy);
        _ = builder.Property(e => e.EffectiveDate);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.ImplementedAt);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(2000);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Ignore(e => e.RequiresImmediateCutover);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}

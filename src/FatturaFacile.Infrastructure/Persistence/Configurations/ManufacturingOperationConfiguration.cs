// <copyright file="ManufacturingOperationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingOperation"/>.</summary>
public sealed class ManufacturingOperationConfiguration : IEntityTypeConfiguration<ManufacturingOperation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingOperation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_operations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RoutingId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.OperationCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.WorkCenterId);
        _ = builder.Property(e => e.MachineCenterId);
        _ = builder.Property(e => e.OperationType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SetupTimeMinutes).HasPrecision(18, 3);
        _ = builder.Property(e => e.RunTimeMinutesPerUnit).HasPrecision(18, 5);
        _ = builder.Property(e => e.LaborTimeMinutesPerUnit).HasPrecision(18, 2);
        _ = builder.Property(e => e.QueueTimeMinutes).HasPrecision(18, 3);
        _ = builder.Property(e => e.WaitTimeMinutes).HasPrecision(18, 2);
        _ = builder.Property(e => e.TeardownTimeMinutes).HasPrecision(18, 2);
        _ = builder.Property(e => e.PostOperationWaitMinutes).HasPrecision(18, 3);
        _ = builder.Property(e => e.MoveTimeMinutes).HasPrecision(18, 3);
        _ = builder.Property(e => e.OverlapTransferBatchQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.RequiredOperators);
        _ = builder.Property(e => e.AlternateWorkCenterIds);
        _ = builder.Property(e => e.SubcontractorContactId);
        _ = builder.Property(e => e.SubcontractUnitCost).HasPrecision(18, 4);
        _ = builder.Ignore(e => e.IsSubcontracted);
        _ = builder.HasIndex(e => new { e.TenantId, e.RoutingId });
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkCenterId });
    }
}

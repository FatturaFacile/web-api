// <copyright file="PackingSessionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps packing sessions.
/// </summary>
public sealed class PackingSessionConfiguration : IEntityTypeConfiguration<PackingSession>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PackingSession> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_packing_sessions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.PackingStationId).IsRequired();
        _ = builder.Property(e => e.PickingWaveId);
        _ = builder.Property(e => e.SalesOrderId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.OperatorUserId);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.DeliveryNoteId);
        _ = builder.Property(e => e.DeliveryNoteNumber).HasMaxLength(60);
        _ = builder.Property(e => e.PackingListPayload);
        _ = builder.HasIndex(e => new { e.TenantId, e.PackingStationId });
        _ = builder.HasIndex(e => new { e.TenantId, e.SalesOrderId, e.Status });
    }
}

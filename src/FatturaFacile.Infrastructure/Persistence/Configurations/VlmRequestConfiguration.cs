// <copyright file="VlmRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="VlmRequest"/> to the Laravel table "wms_vlm_requests".
/// </summary>
public sealed class VlmRequestConfiguration : IEntityTypeConfiguration<VlmRequest>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<VlmRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_vlm_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.VlmDeviceId).IsRequired();
        _ = builder.Property(e => e.CorrelationId).HasMaxLength(VlmRequest.CorrelationIdMaxLength).IsRequired();
        _ = builder.Property(e => e.RequestType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TrayCode).HasMaxLength(VlmRequest.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Bay);
        _ = builder.Property(e => e.PositionCode).HasMaxLength(VlmRequest.CodeMaxLength);
        _ = builder.Property(e => e.StockItemId);
        _ = builder.Property(e => e.LotId);
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.QuantityConfirmed).HasPrecision(18, 4);
        _ = builder.Property(e => e.PickingTaskId);
        _ = builder.Property(e => e.PickingTaskLineId);
        _ = builder.Property(e => e.ExternalReference).HasMaxLength(VlmRequest.ExternalReferenceMaxLength);
        _ = builder.Property(e => e.PayloadJson).HasColumnName("payload");
        _ = builder.Property(e => e.ResponseJson).HasColumnName("response");
        _ = builder.Property(e => e.Attempts);
        _ = builder.Property(e => e.ErrorMessage);
        _ = builder.Property(e => e.RequestedBy);
        _ = builder.Property(e => e.DispatchedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<VlmDevice>().WithMany().HasForeignKey(e => e.VlmDeviceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.CorrelationId).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.VlmDeviceId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.PickingTaskId });
        _ = builder.HasIndex(e => new { e.TenantId, e.PickingTaskLineId, e.Status });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}

// <copyright file="RmaAuthorizationLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RmaEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RmaAuthorizationLine"/> to the table "rma_engine_authorization_lines".
/// </summary>
public sealed class RmaAuthorizationLineConfiguration : IEntityTypeConfiguration<RmaAuthorizationLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RmaAuthorizationLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rma_engine_authorization_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.RmaId);
        _ = builder.Property(l => l.OriginalInvoiceLineId);
        _ = builder.Property(l => l.OriginalOrderLineId);
        _ = builder.Property(l => l.ProductId);
        _ = builder.Property(l => l.Description).HasMaxLength(RmaAuthorizationLine.DescriptionMaxLength).IsRequired();
        _ = builder.Property(l => l.SupplierId);
        _ = builder.Property(l => l.LotOrSerialId);
        _ = builder.Property(l => l.LotNumber).HasMaxLength(RmaAuthorizationLine.IdentifierMaxLength);
        _ = builder.Property(l => l.SerialNumber).HasMaxLength(RmaAuthorizationLine.IdentifierMaxLength);
        _ = builder.Property(l => l.RequestedQty).HasPrecision(18, 4);
        _ = builder.Property(l => l.ApprovedQty).HasPrecision(18, 4);
        _ = builder.Property(l => l.ReceivedQty).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(l => l.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(l => l.ReturnReasonCode).HasMaxLength(30).IsRequired();
        _ = builder.Property(l => l.RestockingFeePercent).HasPrecision(5, 2);
        _ = builder.Property(l => l.PhotoAttachments);
        _ = builder.Property(l => l.InspectionDisposition).HasMaxLength(RmaEngineDispositions.MaxLength);
        _ = builder.Property(l => l.DispositionWarehouseId);
        _ = builder.Property(l => l.InspectionNotes).HasMaxLength(RmaInspectionLog.NotesMaxLength);
        _ = builder.Property(l => l.FinancialResolution).HasMaxLength(RmaEngineResolutions.MaxLength);
        _ = builder.Property(l => l.RestockingFeeAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.NetRefundAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.ReplacementProductId);
        _ = builder.Property(l => l.SettledAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RmaAuthorization>().WithMany().HasForeignKey(l => l.RmaId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.RmaId });
        _ = builder.HasIndex(l => new { l.TenantId, l.OriginalInvoiceLineId });
        _ = builder.HasIndex(l => new { l.TenantId, l.OriginalOrderLineId });
        _ = builder.HasIndex(l => new { l.TenantId, l.SerialNumber });
    }
}

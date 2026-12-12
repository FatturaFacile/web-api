// <copyright file="RmaAuthorizationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RmaEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RmaAuthorization"/> to the table "rma_engine_authorizations".
/// </summary>
public sealed class RmaAuthorizationConfiguration : IEntityTypeConfiguration<RmaAuthorization>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RmaAuthorization> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rma_engine_authorizations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.LegalEntityId);
        _ = builder.Property(r => r.RmaNumber).HasMaxLength(RmaAuthorization.NumberMaxLength).IsRequired();
        _ = builder.Property(r => r.CustomerId);
        _ = builder.Property(r => r.OriginalSalesOrderId);
        _ = builder.Property(r => r.OriginalSalesInvoiceId);
        _ = builder.Property(r => r.ReturnChannel).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.FiscalCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(r => r.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(r => r.WarehouseId);
        _ = builder.Property(r => r.CarrierCode).HasMaxLength(RmaEngineCarriers.CodeMaxLength);
        _ = builder.Property(r => r.TrackingNumber).HasMaxLength(RmaAuthorization.ReferenceMaxLength);
        _ = builder.Property(r => r.ReturnLabelUrl).HasMaxLength(RmaAuthorization.UrlMaxLength);
        _ = builder.Property(r => r.RmaBarcode).HasMaxLength(RmaAuthorization.ReferenceMaxLength);
        _ = builder.Property(r => r.RequestedAt);
        _ = builder.Property(r => r.ApprovedAt);
        _ = builder.Property(r => r.InTransitAt);
        _ = builder.Property(r => r.ReceivedAt);
        _ = builder.Property(r => r.InspectedAt);
        _ = builder.Property(r => r.SettledAt);
        _ = builder.Property(r => r.RejectedAt);
        _ = builder.Property(r => r.Notes).HasMaxLength(RmaAuthorization.NotesMaxLength);
        _ = builder.Property(r => r.RejectionReason).HasMaxLength(RmaAuthorization.NotesMaxLength);
        _ = builder.Property(r => r.WindowOverridden);
        _ = builder.Property(r => r.TotalRefundAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.SettlementSummary);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.RmaNumber }).IsUnique();
        _ = builder.HasIndex(r => new { r.TenantId, r.Status, r.RequestedAt });
        _ = builder.HasIndex(r => new { r.TenantId, r.CustomerId });
        _ = builder.HasIndex(r => new { r.TenantId, r.TrackingNumber });
    }
}

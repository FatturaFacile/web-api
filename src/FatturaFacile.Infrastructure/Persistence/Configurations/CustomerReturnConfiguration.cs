// <copyright file="CustomerReturnConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CustomerReturn"/> to "returns_customer_returns". The customer, the source documents and the warehouse have no
/// foreign keys, as the other cross-module references of the migration.
/// </summary>
public sealed class CustomerReturnConfiguration : IEntityTypeConfiguration<CustomerReturn>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomerReturn> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("returns_customer_returns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.RmaNumber).HasMaxLength(CustomerReturn.NumberMaxLength).IsRequired();
        _ = builder.Property(r => r.RmaBarcode).HasMaxLength(CustomerReturn.BarcodeMaxLength).IsRequired();
        _ = builder.Property(r => r.ReturnTrackingNumber).HasMaxLength(CustomerReturn.TrackingMaxLength);
        _ = builder.Property(r => r.Carrier).HasMaxLength(CustomerReturn.CarrierMaxLength);
        _ = builder.Property(r => r.ContactId);
        _ = builder.Property(r => r.InvoiceId);
        _ = builder.Property(r => r.DeliveryNoteId);
        _ = builder.Property(r => r.SalesOrderId);
        _ = builder.Property(r => r.WarehouseId);
        _ = builder.Property(r => r.ReasonCode).HasMaxLength(ReturnReasonCode.CodeMaxLength).IsRequired();
        _ = builder.Property(r => r.Channel).HasMaxLength(16).IsRequired();
        _ = builder.Property(r => r.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(r => r.RequestedOn);
        _ = builder.Property(r => r.WithinReturnWindow);
        _ = builder.Property(r => r.WithinWarrantyWindow);
        _ = builder.Property(r => r.WindowOverridden);
        _ = builder.Property(r => r.DaysSincePurchase);
        _ = builder.Property(r => r.RestockingFeeApplicable);
        _ = builder.Property(r => r.RestockingFeePercent).HasPrecision(7, 2);
        _ = builder.Property(r => r.RestockingFeeAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.GrossReturnAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.NetRefundableAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.PhotoUrlsJson);
        _ = builder.Property(r => r.CustomerNotes).HasMaxLength(CustomerReturn.NotesMaxLength);
        _ = builder.Property(r => r.InternalNotes).HasMaxLength(CustomerReturn.NotesMaxLength);
        _ = builder.Property(r => r.ResolutionType).HasMaxLength(32);
        _ = builder.Property(r => r.CreditNoteId);
        _ = builder.Property(r => r.CreditNoteReference).HasMaxLength(CustomerReturn.ReferenceMaxLength);
        _ = builder.Property(r => r.ApprovedAt);
        _ = builder.Property(r => r.ApprovedBy);
        _ = builder.Property(r => r.ReceivedAt);
        _ = builder.Property(r => r.InspectedAt);
        _ = builder.Property(r => r.ResolvedAt);
        _ = builder.Property(r => r.ClosedAt);
        _ = builder.Property(r => r.RejectedAt);
        _ = builder.Property(r => r.RejectionReason).HasMaxLength(CustomerReturn.NotesMaxLength);
        _ = builder.Ignore(r => r.PhotoUrls);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.RmaNumber }).IsUnique();
        _ = builder.HasIndex(r => new { r.TenantId, r.Status, r.RequestedOn });
        _ = builder.HasIndex(r => new { r.TenantId, r.ContactId });
        _ = builder.HasIndex(r => new { r.TenantId, r.ReasonCode });
    }
}

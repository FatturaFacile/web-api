// <copyright file="PurchaseOrderDropshipConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PurchaseOrderDropship"/> to "purchase_order_dropships". A purchase order that is deleted leaves the
/// dropshipment standing; the sales order link is not constrained, as in Laravel.
/// </summary>
public sealed class PurchaseOrderDropshipConfiguration : IEntityTypeConfiguration<PurchaseOrderDropship>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseOrderDropship> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_order_dropships");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.CompanyId);
        _ = builder.Property(d => d.PurchaseOrderId).IsRequired();
        _ = builder.Property(d => d.SalesOrderId);
        _ = builder.Property(d => d.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(d => d.RecipientName).HasMaxLength(PurchaseOrderDropship.RecipientMaxLength).IsRequired();
        _ = builder.Property(d => d.RecipientStreet).HasMaxLength(PurchaseOrderDropship.RecipientMaxLength).IsRequired();
        _ = builder.Property(d => d.RecipientHouseNumber).HasMaxLength(20);
        _ = builder.Property(d => d.RecipientPostalCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(d => d.RecipientCity).HasMaxLength(120).IsRequired();
        _ = builder.Property(d => d.RecipientRegion).HasMaxLength(60);
        _ = builder.Property(d => d.RecipientCountryCode).HasMaxLength(2).IsRequired();
        _ = builder.Property(d => d.RecipientPhone).HasMaxLength(40);
        _ = builder.Property(d => d.RecipientEmail).HasMaxLength(PurchaseOrderDropship.RecipientMaxLength);
        _ = builder.Property(d => d.DeliveryNotes);
        _ = builder.Property(d => d.DdtNumber).HasMaxLength(PurchaseOrderDropship.ReferenceMaxLength);
        _ = builder.Property(d => d.DdtIssuedAt);
        _ = builder.Property(d => d.DdtPayload);
        _ = builder.Property(d => d.SupplierShipmentReference).HasMaxLength(120);
        _ = builder.Property(d => d.DeliveryProofReference).HasMaxLength(PurchaseOrderDropship.ReferenceMaxLength);
        _ = builder.Property(d => d.DeliveredAt);
        _ = builder.Property(d => d.BillingAuthorized);
        _ = builder.Property(d => d.BillingAuthorizedAt);
        _ = builder.Property(d => d.BillingAuthorizationReference).HasMaxLength(PurchaseOrderDropship.ReferenceMaxLength);
        _ = builder.Property(d => d.VatScheme).HasMaxLength(40);
        _ = builder.Property(d => d.VatSchemeSource).HasMaxLength(20).IsRequired();
        _ = builder.Property(d => d.VatBuyerCountry).HasMaxLength(2);
        _ = builder.Property(d => d.VatSupplierCountry).HasMaxLength(2);
        _ = builder.Property(d => d.VatCustomerCountry).HasMaxLength(2);
        _ = builder.Property(d => d.VatReverseChargePurchase);
        _ = builder.Property(d => d.VatReverseChargeSale);
        _ = builder.Property(d => d.VatImport);
        _ = builder.Property(d => d.VatZeroRatedSale);
        _ = builder.Property(d => d.VatRequiresForeignRegistration);
        _ = builder.Property(d => d.VatAnnotationKeys);
        _ = builder.Property(d => d.VatLegalReference).HasMaxLength(PurchaseOrderDropship.LegalReferenceMaxLength);
        _ = builder.Property(d => d.IntrastatRequired);
        _ = builder.Property(d => d.IntrastatFlow).HasMaxLength(20);
        _ = builder.Property(d => d.VatOverrideReason);
        _ = builder.Property(d => d.VatOverriddenBy);
        _ = builder.Property(d => d.VatOverriddenAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(d => d.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(d => d.PurchaseOrderId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(d => d.PurchaseOrderId);
        _ = builder.HasIndex(d => d.SalesOrderId);
        _ = builder.HasIndex(d => d.CompanyId);
    }
}

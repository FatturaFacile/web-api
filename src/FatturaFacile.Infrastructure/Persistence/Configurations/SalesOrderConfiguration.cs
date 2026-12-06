// <copyright file="SalesOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SalesOrder"/> to "sales_orders". The price list, the discount policy, the agreement, the sales
/// representative and the workflow instance have no foreign key: those tables are owned by other slices. A quote that
/// is deleted leaves the order standing (the link is cleared).
/// </summary>
public sealed class SalesOrderConfiguration : IEntityTypeConfiguration<SalesOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SalesOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sales_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(o => o.TenantId);
        _ = builder.Property(o => o.ContactId).IsRequired();
        _ = builder.Property(o => o.QuoteId);
        _ = builder.Property(o => o.OrderNumber).HasMaxLength(SalesOrder.ShortTextMaxLength).IsRequired();
        _ = builder.Property(o => o.Date);
        _ = builder.Property(o => o.DueDate);
        _ = builder.Property(o => o.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(o => o.Subtotal).HasPrecision(18, 2);
        _ = builder.Property(o => o.DiscountAmount).HasPrecision(18, 2);
        _ = builder.Property(o => o.TotalNet).HasPrecision(18, 2);
        _ = builder.Property(o => o.TotalTax).HasPrecision(18, 2);
        _ = builder.Property(o => o.TotalGross).HasPrecision(18, 2);
        _ = builder.Property(o => o.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(o => o.Notes);
        _ = builder.Property(o => o.DiscountPolicyId);
        _ = builder.Property(o => o.PriceListId);
        _ = builder.Property(o => o.CustomerAgreementId);
        _ = builder.Property(o => o.SalesRepId);
        _ = builder.Property(o => o.WorkflowInstanceId);
        _ = builder.Property(o => o.CreditStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(o => o.CreditHoldReason);
        _ = builder.Property(o => o.InventoryStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(o => o.FulfillmentStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(o => o.BillingStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(o => o.PaymentTerms).HasMaxLength(SalesOrder.ShortTextMaxLength);
        _ = builder.Property(o => o.ShippingMethod).HasMaxLength(SalesOrder.ShortTextMaxLength);
        _ = builder.Property(o => o.ShippingAddress);
        _ = builder.Property(o => o.BillingAddress);
        _ = builder.Property(o => o.ConfirmedAt);
        _ = builder.Property(o => o.ApprovedBy);
        _ = builder.Property(o => o.ApprovedAt);
        _ = builder.Property(o => o.Incoterm).HasMaxLength(10);
        _ = builder.Property(o => o.IncotermPlace).HasMaxLength(SalesOrder.IncotermPlaceMaxLength);
        _ = builder.Property(o => o.BillingAuthorizedAt);
        _ = builder.Property(o => o.BillingAuthorizationReference).HasMaxLength(255);
        _ = builder.Property(o => o.OrderType).HasMaxLength(30).IsRequired();
        _ = builder.Property(o => o.BlanketAgreementId);
        _ = builder.Property(o => o.WarehouseId);
        _ = builder.Property(o => o.RequestedDeliveryDate);
        _ = builder.Ignore(o => o.IsCallOff);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(o => o.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(o => o.ContactId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Quote>().WithMany().HasForeignKey(o => o.QuoteId).OnDelete(DeleteBehavior.SetNull);

        _ = builder.HasIndex(o => o.Status);
        _ = builder.HasIndex(o => o.QuoteId);
        _ = builder.HasIndex(o => o.BlanketAgreementId);
        _ = builder.HasIndex(o => o.OrderNumber);
        _ = builder.HasIndex(o => new { o.TenantId, o.Date });
        _ = builder.HasIndex(o => new { o.TenantId, o.Status });
    }
}

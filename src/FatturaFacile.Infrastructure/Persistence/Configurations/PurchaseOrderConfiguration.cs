// <copyright file="PurchaseOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PurchaseOrder"/> to "purchase_orders". The table is shared by the purchasing API and the procurement
/// module: the columns of both are mapped, the purchase request has no foreign key (its table belongs to procurement).
/// </summary>
public sealed class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_orders");
        _ = builder.Property(o => o.Locale).HasMaxLength(10);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(o => o.TenantId);
        _ = builder.Property(o => o.SupplierId).IsRequired();
        _ = builder.Property(o => o.PurchaseRequestId);
        _ = builder.Property(o => o.OrderNumber).HasMaxLength(PurchaseOrder.NumberMaxLength).IsRequired();
        _ = builder.Property(o => o.Date);
        _ = builder.Property(o => o.DeliveryDueDate);
        _ = builder.Property(o => o.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(o => o.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(o => o.TotalNet).HasPrecision(18, 2);
        _ = builder.Property(o => o.TotalTax).HasPrecision(18, 2);
        _ = builder.Property(o => o.TotalGross).HasPrecision(18, 2);
        _ = builder.Property(o => o.NetAmount).HasPrecision(18, 2);
        _ = builder.Property(o => o.TaxAmount).HasPrecision(18, 2);
        _ = builder.Property(o => o.TotalAmount).HasPrecision(18, 2);
        _ = builder.Property(o => o.OrderType).HasMaxLength(30).IsRequired();
        _ = builder.Property(o => o.ExchangeRate).HasPrecision(18, 6);
        _ = builder.Property(o => o.Notes);
        MapProcurementColumns(builder);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(o => o.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(o => o.SupplierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(o => o.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<SupplierContract>().WithMany().HasForeignKey(o => o.SupplierContractId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Domain.Buying.Requisitions.PurchaseRequisition>().WithMany().HasForeignKey(o => o.PurchaseRequisitionId).OnDelete(DeleteBehavior.SetNull);

        _ = builder.HasIndex(o => o.Status);
        _ = builder.HasIndex(o => o.OrderNumber);
        _ = builder.HasIndex(o => new { o.TenantId, o.Date });
        _ = builder.HasIndex(o => o.CompanyId);
        _ = builder.HasIndex(o => o.SupplierContractId);
        _ = builder.Property(o => o.CollaborationRevision).IsConcurrencyToken();
    }

    private static void MapProcurementColumns(EntityTypeBuilder<PurchaseOrder> builder)
    {
        _ = builder.Property(o => o.CompanyId);
        _ = builder.Property(o => o.BranchId);
        _ = builder.Property(o => o.DepartmentId);
        _ = builder.Property(o => o.CostCenterId);
        _ = builder.Property(o => o.ProjectId);
        _ = builder.Property(o => o.SupplierContractId);
        _ = builder.Property(o => o.PurchaseRequisitionId);
        _ = builder.Property(o => o.PoNumber).HasMaxLength(PurchaseOrder.NumberMaxLength);
        _ = builder.Property(o => o.ExpectedDeliveryDate);
        _ = builder.Property(o => o.BudgetCommittedAmount).HasPrecision(18, 2);
        _ = builder.Property(o => o.PaymentTermsCode).HasMaxLength(PurchaseOrder.PaymentTermsCodeMaxLength);
        _ = builder.Property(o => o.Incoterms).HasMaxLength(PurchaseOrder.SourceMaxLength);
        _ = builder.Property(o => o.ShippingAddress).IsRequired();
        _ = builder.Property(o => o.IsBudgetEncumbered);
        _ = builder.Property(o => o.IsLocked);
        _ = builder.Property(o => o.SubmittedAt);
        _ = builder.Property(o => o.ApprovedAt);
        _ = builder.Property(o => o.ApprovedBy);
        _ = builder.Property(o => o.SentAt);
        _ = builder.Property(o => o.ClosedAt);
        _ = builder.Property(o => o.WorkflowInstanceId);
        _ = builder.Property(o => o.RfqId);
        _ = builder.Property(o => o.SalesOrderId);
        _ = builder.Property(o => o.IsDropship);
        _ = builder.Property(o => o.SourceType).HasMaxLength(100);
        _ = builder.Property(o => o.SourceId).HasMaxLength(100);
        _ = builder.Property(o => o.DispatchChannel).HasMaxLength(50);
        _ = builder.Property(o => o.SupplierConfirmationNumber).HasMaxLength(100);
        _ = builder.Property(o => o.ConfirmedAt);
        _ = builder.Property(o => o.PromisedDeliveryDate);
        _ = builder.Property(o => o.ExchangeRateDate);
        _ = builder.Property(o => o.ExchangeRateSource).HasMaxLength(PurchaseOrder.SourceMaxLength);
        _ = builder.Property(o => o.ReminderCount);
        _ = builder.Property(o => o.LastReminderAt);
    }
}

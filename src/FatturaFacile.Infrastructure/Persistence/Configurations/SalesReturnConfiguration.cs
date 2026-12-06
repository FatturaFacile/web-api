// <copyright file="SalesReturnConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SalesReturn"/> to "sales_returns". The source documents, the credit note and the warehouse have no foreign
/// key (the warehouses are not part of this API yet and the documents may be deleted independently).
/// </summary>
public sealed class SalesReturnConfiguration : IEntityTypeConfiguration<SalesReturn>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SalesReturn> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sales_returns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.ContactId).IsRequired();
        _ = builder.Property(r => r.ReturnNumber).HasMaxLength(SalesReturn.NumberMaxLength).IsRequired();
        _ = builder.Property(r => r.Date);
        _ = builder.Property(r => r.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(r => r.SalesOrderId);
        _ = builder.Property(r => r.DeliveryNoteId);
        _ = builder.Property(r => r.InvoiceId);
        _ = builder.Property(r => r.WarehouseId);
        _ = builder.Property(r => r.Reason).IsRequired();
        _ = builder.Property(r => r.Notes);
        _ = builder.Property(r => r.CreditNoteId);
        _ = builder.Property(r => r.ApprovedBy);
        _ = builder.Property(r => r.ApprovedAt);
        _ = builder.Property(r => r.ReceivedAt);
        _ = builder.Property(r => r.CreditedAt);
        _ = builder.Property(r => r.RejectionReason);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(r => r.ContactId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(r => r.InvoiceId);
        _ = builder.HasIndex(r => new { r.TenantId, r.Status });
        _ = builder.HasIndex(r => new { r.TenantId, r.Date });
    }
}

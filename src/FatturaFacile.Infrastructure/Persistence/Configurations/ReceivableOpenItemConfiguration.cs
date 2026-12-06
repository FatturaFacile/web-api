// <copyright file="ReceivableOpenItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ReceivableOpenItem"/> to "receivable_items". The tenant and the customer cascade on delete, as in Laravel.
/// </summary>
public sealed class ReceivableOpenItemConfiguration : IEntityTypeConfiguration<ReceivableOpenItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReceivableOpenItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("receivable_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId).IsRequired();
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DocumentNumber);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.OriginalAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.OpenAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.IssueDate);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.ValueDate);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DisputeReason).HasMaxLength(ReceivableOpenItem.DisputeReasonMaxLength);
        _ = builder.Property(e => e.DisputedAt);
        _ = builder.Ignore(e => e.IsOpen);
        _ = builder.Ignore(e => e.IsWrittenOff);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.Status });
        _ = builder.HasIndex(e => new { e.InvoiceId, e.Sequence });
    }
}

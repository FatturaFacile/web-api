// <copyright file="PayableOpenItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PayableOpenItem"/> to "ap_open_items". The tenant cascades on delete, as in Laravel; the supplier and the
/// received document are plain identifiers.
/// </summary>
public sealed class PayableOpenItemConfiguration : IEntityTypeConfiguration<PayableOpenItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayableOpenItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ap_open_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId).IsRequired();
        _ = builder.Property(e => e.PassiveInvoiceId);
        _ = builder.Property(e => e.Source).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(PayableOpenItem.ShortTextMaxLength).IsRequired();
        _ = builder.Property(e => e.DocumentDate);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.OriginalAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.PaidAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.DiscountTakenAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.OpenAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditorIban);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.StatusBeforeHold).HasMaxLength(30);
        _ = builder.Property(e => e.HoldReason);
        _ = builder.Property(e => e.HeldAt);
        _ = builder.Property(e => e.HeldBy);
        _ = builder.Property(e => e.SkontoPercentage).HasPrecision(5, 2);
        _ = builder.Property(e => e.SkontoDays);
        _ = builder.Property(e => e.Notes);
        _ = builder.Ignore(e => e.IsCreditNote);
        _ = builder.Ignore(e => e.IsHeld);
        _ = builder.Ignore(e => e.HasOpenBalance);
        _ = builder.Ignore(e => e.IsPartiallyPaid);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasIndex(e => e.PassiveInvoiceId);
    }
}

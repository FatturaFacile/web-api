// <copyright file="Us1099PaymentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Us1099Payment"/> to the Laravel table "us_1099_payments": the payments reported on the 1099 forms.
/// </summary>
public sealed class Us1099PaymentConfiguration : IEntityTypeConfiguration<Us1099Payment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Us1099Payment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("us_1099_payments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RecipientId).IsRequired();
        _ = builder.Property(e => e.SupplierPaymentId);
        _ = builder.Property(e => e.PaidOn);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.FormType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Box).HasMaxLength(Us1099Payment.BoxMaxLength).IsRequired();
        _ = builder.Property(e => e.PaymentMethod).HasMaxLength(Us1099Payment.MethodMaxLength);
        _ = builder.Property(e => e.Reference).HasMaxLength(Us1099Payment.ReferenceMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Us1099Recipient>().WithMany().HasForeignKey(e => e.RecipientId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.RecipientId });
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierPaymentId }).IsUnique().HasFilter("supplier_payment_id IS NOT NULL AND deleted_at IS NULL");
    }
}

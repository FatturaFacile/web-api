// <copyright file="SupplierPaymentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SupplierPayment"/> to "supplier_payments". The bank statement line has no foreign key (the banking
/// tables are not part of this API yet); the offset document is a plain identifier.
/// </summary>
public sealed class SupplierPaymentConfiguration : IEntityTypeConfiguration<SupplierPayment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierPayment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_payments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.PassiveInvoiceId).IsRequired();
        _ = builder.Property(p => p.Amount).HasPrecision(18, 2);
        _ = builder.Property(p => p.PaidAt);
        _ = builder.Property(p => p.Type).HasMaxLength(50).IsRequired();
        _ = builder.Property(p => p.Reference).HasMaxLength(255);
        _ = builder.Property(p => p.Notes);
        _ = builder.Property(p => p.BankStatementLineId);
        _ = builder.Property(p => p.Currency).HasMaxLength(3);
        _ = builder.Property(p => p.OffsetPassiveInvoiceId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PassiveInvoice>().WithMany().HasForeignKey(p => p.PassiveInvoiceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => p.PassiveInvoiceId);
    }
}

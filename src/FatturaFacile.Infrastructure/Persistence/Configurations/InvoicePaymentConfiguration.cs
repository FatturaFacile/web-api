// <copyright file="InvoicePaymentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InvoicePayment"/> to "payments". The bank links have no foreign key (the banking tables are not part
/// of this API yet).
/// </summary>
public sealed class InvoicePaymentConfiguration : IEntityTypeConfiguration<InvoicePayment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InvoicePayment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.InvoiceId).IsRequired();
        _ = builder.Property(p => p.Amount).HasPrecision(18, 2);
        _ = builder.Property(p => p.PaidAt);
        _ = builder.Property(p => p.PaymentMethod).HasMaxLength(InvoicePayment.MethodMaxLength);
        _ = builder.Property(p => p.Reference).HasMaxLength(InvoicePayment.ReferenceMaxLength);
        _ = builder.Property(p => p.Notes);
        _ = builder.Property(p => p.Type).HasMaxLength(30).IsRequired();
        _ = builder.Property(p => p.BankStatementLineId);
        _ = builder.Property(p => p.BankAccountId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(p => p.InvoiceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => p.TenantId);
        _ = builder.HasIndex(p => p.InvoiceId);
    }
}

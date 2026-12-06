// <copyright file="InvoiceInstallmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InvoiceInstallment"/> to "invoice_installments". An invoice with a payment schedule cannot be deleted (restrict),
/// as in Laravel.
/// </summary>
public sealed class InvoiceInstallmentConfiguration : IEntityTypeConfiguration<InvoiceInstallment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InvoiceInstallment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("invoice_installments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.InvoiceId).IsRequired();
        _ = builder.Property(i => i.Sequence);
        _ = builder.Property(i => i.DueDate);
        _ = builder.Property(i => i.Amount).HasPrecision(18, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(i => i.InvoiceId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(i => new { i.InvoiceId, i.Sequence });
    }
}

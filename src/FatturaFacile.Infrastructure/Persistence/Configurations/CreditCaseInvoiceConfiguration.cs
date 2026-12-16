// <copyright file="CreditCaseInvoiceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CreditCaseInvoice"/> to the Laravel table "credit_case_invoices".</summary>
public sealed class CreditCaseInvoiceConfiguration : IEntityTypeConfiguration<CreditCaseInvoice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditCaseInvoice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("credit_case_invoices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CaseId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.InvoiceNumber).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.DueOn);
        _ = builder.Property(e => e.OutstandingAmount).HasPrecision(15, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.InvoiceId });
        _ = builder.HasIndex(e => e.CaseId);
    }
}

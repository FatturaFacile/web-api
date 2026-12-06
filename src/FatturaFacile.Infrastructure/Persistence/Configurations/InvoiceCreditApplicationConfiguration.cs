// <copyright file="InvoiceCreditApplicationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InvoiceCreditApplication"/> to "invoice_credit_applications". The target invoice keeps the column name of the
/// Laravel table ("original_invoice_id"). Deleting either invoice deletes the application.
/// </summary>
public sealed class InvoiceCreditApplicationConfiguration : IEntityTypeConfiguration<InvoiceCreditApplication>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InvoiceCreditApplication> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("invoice_credit_applications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.CreditNoteId).IsRequired();
        _ = builder.Property(a => a.TargetInvoiceId).HasColumnName("original_invoice_id").IsRequired();
        _ = builder.Property(a => a.AppliedAmount).HasPrecision(18, 2);
        _ = builder.Property(a => a.ApplicationDate);
        _ = builder.Property(a => a.Notes);
        _ = builder.Property(a => a.AppliedBy);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(a => a.CreditNoteId).OnDelete(DeleteBehavior.NoAction);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(a => a.TargetInvoiceId).OnDelete(DeleteBehavior.NoAction);
        _ = builder.HasIndex(a => a.CreditNoteId);
        _ = builder.HasIndex(a => a.TargetInvoiceId);
    }
}

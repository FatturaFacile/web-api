// <copyright file="CustomerLedgerEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CustomerLedgerEntry"/> to "customer_ledger_entries". The tenant and the customer cascade on delete, as in Laravel.
/// </summary>
public sealed class CustomerLedgerEntryConfiguration : IEntityTypeConfiguration<CustomerLedgerEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomerLedgerEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customer_ledger_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId).IsRequired();
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.EntryNumber).IsRequired();
        _ = builder.Property(e => e.EntryDate);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.EntryType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DocumentReference);
        _ = builder.Property(e => e.DebitAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.BalanceAfter).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ExchangeRate).HasPrecision(18, 6);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ClearedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ClearedAt);
        _ = builder.Property(e => e.GlJournalEntryId);
        _ = builder.Property(e => e.Notes);
        _ = builder.Ignore(e => e.OutstandingAmount);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.EntryDate });
        _ = builder.HasIndex(e => e.EntryNumber);
    }
}

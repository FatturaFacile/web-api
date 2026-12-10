// <copyright file="RecurringContractConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RecurringContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RecurringContract"/> to the Laravel table "recurring_contracts": the number is unique in a company among the
/// contracts that were not deleted.
/// </summary>
public sealed class RecurringContractConfiguration : IEntityTypeConfiguration<RecurringContract>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RecurringContract> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("recurring_contracts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.CustomerId).IsRequired();
        _ = builder.Property(c => c.ContractNumber).HasMaxLength(RecurringContract.NumberMaxLength).IsRequired();
        _ = builder.Property(c => c.Title).HasMaxLength(RecurringContract.TitleMaxLength).IsRequired();
        _ = builder.Property(c => c.ContractType).HasMaxLength(32).IsRequired();
        _ = builder.Property(c => c.Status).HasMaxLength(32).IsRequired();
        _ = builder.Property(c => c.StartDate);
        _ = builder.Property(c => c.EndDate);
        _ = builder.Property(c => c.BillingFrequency).HasMaxLength(32).IsRequired();
        _ = builder.Property(c => c.CustomIntervalDays);
        _ = builder.Property(c => c.BillingTiming).HasMaxLength(32).IsRequired();
        _ = builder.Property(c => c.NextBillingDate);
        _ = builder.Property(c => c.LastBilledDate);
        _ = builder.Property(c => c.AutoRenew);
        _ = builder.Property(c => c.RenewalPeriodMonths);
        _ = builder.Property(c => c.NoticePeriodDays);
        _ = builder.Property(c => c.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(c => c.PaymentTermId);
        _ = builder.Property(c => c.PaymentMethod).HasMaxLength(RecurringContract.PaymentMethodMaxLength);
        _ = builder.Property(c => c.InvoiceAutoIssue);
        _ = builder.Property(c => c.Notes);
        _ = builder.Property(c => c.CancellationReason);
        _ = builder.Property(c => c.CancelledAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(c => c.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PaymentTerm>().WithMany().HasForeignKey(c => c.PaymentTermId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(c => new { c.TenantId, c.ContractNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(c => new { c.TenantId, c.Status });
        _ = builder.HasIndex(c => new { c.TenantId, c.CustomerId });
        _ = builder.HasIndex(c => new { c.TenantId, c.NextBillingDate });
    }
}

// <copyright file="BillingRunItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BillingRunItem"/> to the Laravel table "recurring_billing_run_items": the idempotency key is unique in a
/// company.
/// </summary>
public sealed class BillingRunItemConfiguration : IEntityTypeConfiguration<BillingRunItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BillingRunItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("recurring_billing_run_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.RunId).IsRequired();
        _ = builder.Property(i => i.RecurringContractId).IsRequired();
        _ = builder.Property(i => i.BillingPeriodStart);
        _ = builder.Property(i => i.BillingPeriodEnd);
        _ = builder.Property(i => i.IdempotencyKey).HasMaxLength(BillingRunItem.KeyMaxLength).IsRequired();
        _ = builder.Property(i => i.InvoiceId);
        _ = builder.Property(i => i.Status).HasMaxLength(32).IsRequired();
        _ = builder.Property(i => i.ErrorMessage);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BillingRun>().WithMany().HasForeignKey(i => i.RunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RecurringContract>().WithMany().HasForeignKey(i => i.RecurringContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(i => i.InvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(i => new { i.TenantId, i.IdempotencyKey }).IsUnique();
        _ = builder.HasIndex(i => new { i.TenantId, i.RecurringContractId });
        _ = builder.HasIndex(i => new { i.TenantId, i.RunId });
    }
}

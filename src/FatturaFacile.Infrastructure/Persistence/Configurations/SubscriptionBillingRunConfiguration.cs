// <copyright file="SubscriptionBillingRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SubscriptionBillingRun"/> to the Laravel table "sub_billing_runs".
/// </summary>
public sealed class SubscriptionBillingRunConfiguration : IEntityTypeConfiguration<SubscriptionBillingRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SubscriptionBillingRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_billing_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.RunNumber).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.PeriodStart);
        _ = builder.Property(e => e.PeriodEnd);
        _ = builder.Property(e => e.ExecutionDate);
        _ = builder.Property(e => e.ExecutedBy);
        _ = builder.Property(e => e.TotalSubscriptionsEvaluated);
        _ = builder.Property(e => e.SuccessfulInvoicesCount);
        _ = builder.Property(e => e.FailedInvoicesCount);
        _ = builder.Property(e => e.TotalInvoicedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ErrorsLog);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.RunNumber);
    }
}

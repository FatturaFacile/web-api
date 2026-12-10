// <copyright file="BillingRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RecurringContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BillingRun"/> to the Laravel table "recurring_billing_runs".
/// </summary>
public sealed class BillingRunConfiguration : IEntityTypeConfiguration<BillingRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BillingRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("recurring_billing_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.RunType).HasMaxLength(32).IsRequired();
        _ = builder.Property(r => r.TargetDate);
        _ = builder.Property(r => r.Status).HasMaxLength(32).IsRequired();
        _ = builder.Property(r => r.ContractsProcessed);
        _ = builder.Property(r => r.InvoicesGenerated);
        _ = builder.Property(r => r.TotalAmount).HasPrecision(15, 4);
        _ = builder.Property(r => r.StartedAt);
        _ = builder.Property(r => r.FinishedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.Status });
        _ = builder.HasIndex(r => new { r.TenantId, r.TargetDate });
    }
}

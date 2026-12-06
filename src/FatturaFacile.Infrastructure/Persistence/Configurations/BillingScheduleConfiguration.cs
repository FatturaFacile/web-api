// <copyright file="BillingScheduleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BillingSchedule"/> to "billing_schedules". The customer and the tenant cascade on delete; an order with a plan is
/// not deleted (restrict). The customer agreement has no foreign key (not ported yet).
/// </summary>
public sealed class BillingScheduleConfiguration : IEntityTypeConfiguration<BillingSchedule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BillingSchedule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("billing_schedules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.CustomerId).IsRequired();
        _ = builder.Property(s => s.SalesOrderId);
        _ = builder.Property(s => s.CustomerAgreementId);
        _ = builder.Property(s => s.ScheduleNumber).HasMaxLength(BillingSchedule.NumberMaxLength).IsRequired();
        _ = builder.Property(s => s.ScheduleType).HasMaxLength(30).IsRequired();
        _ = builder.Property(s => s.Frequency).HasMaxLength(30);
        _ = builder.Property(s => s.TotalAmount).HasPrecision(18, 2);
        _ = builder.Property(s => s.BilledAmount).HasPrecision(18, 2);
        _ = builder.Property(s => s.RemainingAmount).HasPrecision(18, 2);
        _ = builder.Property(s => s.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(s => s.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(s => s.StartDate);
        _ = builder.Property(s => s.EndDate);
        _ = builder.Property(s => s.NextBillingDate);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(s => s.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesOrder>().WithMany().HasForeignKey(s => s.SalesOrderId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(s => s.Status);
        _ = builder.HasIndex(s => s.SalesOrderId);
    }
}

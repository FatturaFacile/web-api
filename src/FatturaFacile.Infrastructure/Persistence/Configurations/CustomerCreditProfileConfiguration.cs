// <copyright file="CustomerCreditProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CustomerCreditProfile"/> to "customer_credit_profiles". The tenant and the customer cascade on delete, as in Laravel.
/// </summary>
public sealed class CustomerCreditProfileConfiguration : IEntityTypeConfiguration<CustomerCreditProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomerCreditProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customer_credit_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId).IsRequired();
        _ = builder.Property(e => e.CreditLimit).HasPrecision(18, 2);
        _ = builder.Property(e => e.UsedCredit).HasPrecision(18, 2);
        _ = builder.Property(e => e.PendingOrdersAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalExposure).HasPrecision(18, 2);
        _ = builder.Property(e => e.OverdueAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.OverdueInvoicesCount);
        _ = builder.Property(e => e.MaxOverdueDays);
        _ = builder.Property(e => e.CreditStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.RiskRating).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.IsCreditHold);
        _ = builder.Property(e => e.HoldReason);
        _ = builder.Property(e => e.LastEvaluatedAt);
        _ = builder.Property(e => e.EvaluatedBy);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId });
    }
}

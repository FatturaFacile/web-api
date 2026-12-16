// <copyright file="DunningPaymentPlanConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DunningPaymentPlan"/> to the Laravel table "dc_payment_plans".</summary>
public sealed class DunningPaymentPlanConfiguration : IEntityTypeConfiguration<DunningPaymentPlan>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningPaymentPlan> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dc_payment_plans");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.TotalAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ReceivableItemIds).IsRequired();
        _ = builder.Property(e => e.Installments).IsRequired();
        _ = builder.Property(e => e.Notes);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.Status });
    }
}

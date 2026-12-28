// <copyright file="CustomerPaymentModelConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomerPaymentModel"/>.</summary>
public sealed class CustomerPaymentModelConfiguration : IEntityTypeConfiguration<CustomerPaymentModel>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomerPaymentModel> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("customer_payment_behavior_models");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.SampleSize);
        _ = builder.Property(e => e.AverageDaysLate).HasPrecision(10, 2);
        _ = builder.Property(e => e.StdDevDaysLate).HasPrecision(10, 2);
        _ = builder.Property(e => e.OnTimePaymentProbability).HasPrecision(6, 4);
        _ = builder.Property(e => e.PredictedCollectionDateOffsetDays);
        _ = builder.Property(e => e.PaymentRiskTier).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.LastTrainedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

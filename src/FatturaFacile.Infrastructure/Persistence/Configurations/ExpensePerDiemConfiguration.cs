// <copyright file="ExpensePerDiemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExpensePerDiem"/> to the exm_per_diems table.</summary>
public sealed class ExpensePerDiemConfiguration : IEntityTypeConfiguration<ExpensePerDiem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExpensePerDiem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exm_per_diems");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ExpenseReportId);
        _ = builder.Property(e => e.CountryCode).HasMaxLength(2);
        _ = builder.Property(e => e.DestinationType).HasMaxLength(20);
        _ = builder.Property(e => e.AllowanceMethod).HasMaxLength(20);
        _ = builder.Property(e => e.TripStartAt);
        _ = builder.Property(e => e.TripEndAt);
        _ = builder.Property(e => e.DurationHours).HasPrecision(10, 2);
        _ = builder.Property(e => e.DaysCount).HasPrecision(10, 2);
        _ = builder.Property(e => e.AllowanceRatePerDay).HasPrecision(15, 2);
        _ = builder.Property(e => e.GrossAllowanceAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.DailyTaxFreeLimit).HasPrecision(15, 2);
        _ = builder.Property(e => e.TaxFreeAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TaxableExcessAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.MealsLodgingReductions).HasPrecision(15, 2);
        _ = builder.Property(e => e.LodgingReimbursed);
        _ = builder.Property(e => e.MealsReimbursed);
        _ = builder.Property(e => e.WarningsJson);
        _ = builder.HasIndex(e => e.ExpenseReportId);
    }
}

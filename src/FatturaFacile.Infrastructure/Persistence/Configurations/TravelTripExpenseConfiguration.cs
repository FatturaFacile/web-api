// <copyright file="TravelTripExpenseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TravelTripExpense"/> to the travel_trip_expenses table.</summary>
public sealed class TravelTripExpenseConfiguration : IEntityTypeConfiguration<TravelTripExpense>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TravelTripExpense> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("travel_trip_expenses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.TripId);
        _ = builder.Property(e => e.ExpenseId);

        // Not unique in the database: a soft-deleted (unlinked) row keeps the expense, the application checks the live links.
        _ = builder.HasIndex(e => new { e.TenantId, e.ExpenseId });
        _ = builder.HasIndex(e => new { e.TenantId, e.TripId });
    }
}

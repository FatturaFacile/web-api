// <copyright file="HrMealBookingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MealBooking"/>.</summary>
public sealed class HrMealBookingConfiguration : IEntityTypeConfiguration<MealBooking>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MealBooking> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_time_meal_bookings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.MealDate);
        _ = builder.Property(e => e.MealType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.Property(e => e.Source).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Note).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.MealDate, e.MealType }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

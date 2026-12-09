// <copyright file="SchoolBookingWorkshopConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SchoolBookingWorkshop"/> to the Laravel table "adv_school_booking_workshops".
/// </summary>
public sealed class SchoolBookingWorkshopConfiguration : IEntityTypeConfiguration<SchoolBookingWorkshop>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SchoolBookingWorkshop> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_school_booking_workshops");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SchoolBookingId);
        _ = builder.Property(e => e.WorkshopId);
        _ = builder.Property(e => e.QuantityStudents);
        _ = builder.Property(e => e.UnitPrice).HasPrecision(10, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SchoolBooking>().WithMany().HasForeignKey(e => e.SchoolBookingId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<EducationalWorkshop>().WithMany().HasForeignKey(e => e.WorkshopId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.SchoolBookingId);
        _ = builder.HasIndex(e => e.WorkshopId);
    }
}

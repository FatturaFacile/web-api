// <copyright file="DockBookingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DockBooking"/>.</summary>
public sealed class DockBookingConfiguration : IEntityTypeConfiguration<DockBooking>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DockBooking> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dock_scheduling_bookings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.DockDoorId);
        _ = builder.Property(e => e.WmsAppointmentId);
        _ = builder.Property(e => e.BookingReference).HasMaxLength(20);
        _ = builder.Property(e => e.ReferenceType).HasMaxLength(30);
        _ = builder.Property(e => e.ReferenceId);
        _ = builder.Property(e => e.ReferenceNumber).HasMaxLength(80);
        _ = builder.Property(e => e.Direction).HasMaxLength(30);
        _ = builder.Property(e => e.Status).HasMaxLength(30);
        _ = builder.Property(e => e.ScheduledStartAt);
        _ = builder.Property(e => e.ScheduledEndAt);
        _ = builder.Property(e => e.DurationMinutes);
        _ = builder.Property(e => e.PalletCount);
        _ = builder.Property(e => e.ParcelCount);
        _ = builder.Property(e => e.CargoNotes).HasMaxLength(2000);
        _ = builder.Property(e => e.RequiresColdChain);
        _ = builder.Property(e => e.Equipment);
        _ = builder.Property(e => e.AdrItems);
        _ = builder.Property(e => e.AdrAssessment);
        _ = builder.Property(e => e.AdrCheckedAt);
        _ = builder.Property(e => e.CarrierCompanyName).HasMaxLength(160);
        _ = builder.Property(e => e.TractorPlate).HasMaxLength(20);
        _ = builder.Property(e => e.TrailerPlate).HasMaxLength(20);
        _ = builder.Property(e => e.DriverName).HasMaxLength(120);
        _ = builder.Property(e => e.DriverPhone).HasMaxLength(40);
        _ = builder.Property(e => e.DriverEmail).HasMaxLength(160);
        _ = builder.Property(e => e.DriverLanguage).HasMaxLength(2);
        _ = builder.Property(e => e.CancellationReason).HasMaxLength(500);
        _ = builder.Property(e => e.TokenHash).HasMaxLength(64);
        _ = builder.Property(e => e.TokenExpiresAt);
        _ = builder.Property(e => e.QrAccessCode).HasMaxLength(80);
        _ = builder.Property(e => e.WaitingBay).HasMaxLength(10);
        _ = builder.Property(e => e.CalledDockDoorId);
        _ = builder.Property(e => e.GateCheckInAt);
        _ = builder.Property(e => e.CalledToDockAt);
        _ = builder.Property(e => e.OperationsStartedAt);
        _ = builder.Property(e => e.OperationsCompletedAt);
        _ = builder.Property(e => e.GateExitAt);
        _ = builder.Property(e => e.SafetyData);
        _ = builder.Property(e => e.NotificationLog);
        _ = builder.Property(e => e.GracePeriodMinutes);
        _ = builder.Property(e => e.ForceMajeureReason).HasMaxLength(500);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.ScheduledStartAt });
        _ = builder.HasIndex(e => e.BookingReference);
        _ = builder.HasIndex(e => e.TokenHash);
        _ = builder.HasIndex(e => e.QrAccessCode);
        _ = builder.HasIndex(e => e.WmsAppointmentId);
    }
}

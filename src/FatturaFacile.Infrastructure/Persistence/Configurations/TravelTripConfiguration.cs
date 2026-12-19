// <copyright file="TravelTripConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TravelTrip"/> to the travel_trips table.</summary>
public sealed class TravelTripConfiguration : IEntityTypeConfiguration<TravelTrip>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TravelTrip> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("travel_trips");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Number).HasMaxLength(30);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Purpose).HasMaxLength(500);
        _ = builder.Property(e => e.DestinationCity).HasMaxLength(120);
        _ = builder.Property(e => e.DestinationCountry).HasMaxLength(2);
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.DepartureTime).HasMaxLength(5);
        _ = builder.Property(e => e.ReturnTime).HasMaxLength(5);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.RateJurisdiction).HasMaxLength(2);
        _ = builder.Property(e => e.EstimatedBudget).HasPrecision(15, 2);
        _ = builder.Property(e => e.AdvanceAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.AdvancePaidAt);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.RejectedBy);
        _ = builder.Property(e => e.RejectedAt);
        _ = builder.Property(e => e.RejectionReason);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.ReconciledAt);
        _ = builder.Property(e => e.ReconciledBy);
        _ = builder.Property(e => e.ReconciledExpensesTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.ReconciledPerDiemTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.ReconciledMileageTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.ReconciledAdvanceTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.ReconciledBalance).HasPrecision(15, 2);
        _ = builder.Property(e => e.ReconciledDirection).HasMaxLength(20);

        // The number is not unique in the database: a soft-deleted trip keeps its number and the next number is taken
        // from the live trips, so the sequence is guarded by the transaction of the create command.
        _ = builder.HasIndex(e => new { e.TenantId, e.Number });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId });
        _ = builder.HasIndex(e => new { e.TenantId, e.StartDate });
    }
}

// <copyright file="SchoolBookingWorkshop.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// A workshop booked by a school trip, with the price per student it had when it was booked.
/// </summary>
/// <param name="schoolBookingId">The booking.</param>
/// <param name="workshopId">The workshop.</param>
/// <param name="quantityStudents">The students who take part.</param>
/// <param name="unitPrice">The price per student.</param>
public sealed class SchoolBookingWorkshop(Guid schoolBookingId, Guid workshopId, int quantityStudents, decimal unitPrice) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the booking.</summary>
    public Guid SchoolBookingId { get; } = schoolBookingId;

    /// <summary>Gets the workshop.</summary>
    public Guid WorkshopId { get; } = workshopId;

    /// <summary>Gets the students who take part.</summary>
    public int QuantityStudents { get; } = quantityStudents;

    /// <summary>Gets the price per student.</summary>
    public decimal UnitPrice { get; } = unitPrice;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

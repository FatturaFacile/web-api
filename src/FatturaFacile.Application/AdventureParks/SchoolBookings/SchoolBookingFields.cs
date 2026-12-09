// <copyright file="SchoolBookingFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// The fields of a school booking as received. The creation and the change take the same body: a field that is not sent keeps its
/// value on a change, an explicit null clears an optional one.
/// </summary>
public abstract record SchoolBookingFields
{
    /// <summary>Gets the institute.</summary>
    public Optional<string?> InstituteName { get; init; }

    /// <summary>Gets the mechanographic code.</summary>
    public Optional<string?> MechanographicCode { get; init; }

    /// <summary>Gets the IPA office code.</summary>
    public Optional<string?> IpaOfficeCode { get; init; }

    /// <summary>Gets the CIG, required with the split payment.</summary>
    public Optional<string?> CigCode { get; init; }

    /// <summary>Gets the CUP.</summary>
    public Optional<string?> CupCode { get; init; }

    /// <summary>Gets whether the VAT is paid to the tax office; a body without it means yes.</summary>
    public Optional<bool?> SplitPayment { get; init; }

    /// <summary>Gets the day of the visit.</summary>
    public Optional<DateOnly?> VisitDate { get; init; }

    /// <summary>Gets the start as "HH:mm".</summary>
    public Optional<string?> StartTime { get; init; }

    /// <summary>Gets the end as "HH:mm".</summary>
    public Optional<string?> EndTime { get; init; }

    /// <summary>Gets the workshops, as identifiers.</summary>
    public Optional<IReadOnlyList<string>?> WorkshopIds { get; init; }

    /// <summary>Gets whether the picnic area is reserved.</summary>
    public Optional<bool?> PicnicReserved { get; init; }

    /// <summary>Gets the paying students.</summary>
    public Optional<int?> PayingStudents { get; init; }

    /// <summary>Gets the students with a disability.</summary>
    public Optional<int?> DisabledStudents { get; init; }

    /// <summary>Gets the accompanying teachers.</summary>
    public Optional<int?> AccompanyingTeachers { get; init; }

    /// <summary>Gets the customer contact.</summary>
    public Optional<Guid?> CustomerContactId { get; init; }

    /// <summary>Gets the workshop identifiers (validated before they are read).</summary>
    /// <returns>The distinct identifiers in the order they were sent.</returns>
    public IReadOnlyList<Guid> WorkshopGuids() =>
        [.. (WorkshopIds.Value ?? []).Select(Guid.Parse).Distinct()];

    /// <summary>Copies the sent fields on a booking.</summary>
    /// <param name="booking">The booking.</param>
    public void ApplyTo(SchoolBooking booking)
    {
        ArgumentNullException.ThrowIfNull(booking);
        if (InstituteName.HasValue)
        {
            booking.InstituteName = InstituteName.Value!;
        }

        if (IpaOfficeCode.HasValue)
        {
            booking.IpaOfficeCode = IpaOfficeCode.Value!;
        }

        if (MechanographicCode.HasValue)
        {
            booking.MechanographicCode = MechanographicCode.Value;
        }

        if (CigCode.HasValue)
        {
            booking.CigCode = CigCode.Value;
        }

        if (CupCode.HasValue)
        {
            booking.CupCode = CupCode.Value;
        }

        booking.SplitPayment = SplitPayment.Value ?? true;
        booking.VisitDate = VisitDate.Value ?? booking.VisitDate;
        booking.StartTime = StartTime.Value ?? booking.StartTime;
        booking.EndTime = EndTime.Value ?? booking.EndTime;
        booking.PayingStudents = PayingStudents.Value ?? booking.PayingStudents;
        booking.PicnicReserved = PicnicReserved.HasValue ? PicnicReserved.Value ?? false : booking.PicnicReserved;
        booking.DisabledStudents = DisabledStudents.HasValue ? DisabledStudents.Value ?? 0 : booking.DisabledStudents;
        booking.AccompanyingTeachers = AccompanyingTeachers.HasValue ? AccompanyingTeachers.Value ?? 0 : booking.AccompanyingTeachers;
        if (CustomerContactId.HasValue)
        {
            booking.CustomerContactId = CustomerContactId.Value;
        }
    }
}

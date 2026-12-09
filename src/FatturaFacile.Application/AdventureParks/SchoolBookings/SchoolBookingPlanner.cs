// <copyright file="SchoolBookingPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Workshops;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// The rules that price and place a school trip: the workshops that can be booked, the quote, the seats of the picnic area and the
/// customer contact.
/// </summary>
/// <param name="catalogue">The workshop catalogue.</param>
/// <param name="settings">The parameters of the park.</param>
/// <param name="bookings">The bookings.</param>
/// <param name="lines">The workshops of the bookings.</param>
/// <param name="contacts">The contacts.</param>
public sealed class SchoolBookingPlanner(
    WorkshopCatalogue catalogue,
    ParkSettingsReader settings,
    IRepository<SchoolBooking> bookings,
    IRepository<SchoolBookingWorkshop> lines,
    IRepository<Contact> contacts)
{
    /// <summary>Gets the active workshops of the catalogue behind some identifiers.</summary>
    /// <param name="ids">The identifiers, each used once.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The workshops in the order of the identifiers.</returns>
    /// <exception cref="AdventureParksRuleException">A workshop is unknown or inactive.</exception>
    public Task<IReadOnlyList<EducationalWorkshop>> ResolveWorkshopsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return ResolveCoreAsync(ids, cancellationToken);
    }

    /// <summary>Prices a trip.</summary>
    /// <param name="payingStudents">The paying students.</param>
    /// <param name="disabledStudents">The students with a disability.</param>
    /// <param name="accompanyingTeachers">The accompanying teachers.</param>
    /// <param name="workshops">The workshops.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote.</returns>
    public Task<SchoolQuote> QuoteAsync(
        int payingStudents,
        int disabledStudents,
        int accompanyingTeachers,
        IEnumerable<EducationalWorkshop> workshops,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(workshops);
        return QuoteCoreAsync(payingStudents, disabledStudents, accompanyingTeachers, workshops, cancellationToken);
    }

    /// <summary>Prices a booking and checks that its picnic seats fit the day.</summary>
    /// <param name="booking">The booking.</param>
    /// <param name="workshops">Its workshops.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the booking is priced.</returns>
    /// <exception cref="AdventureParksRuleException">The picnic area is full on the day.</exception>
    public Task PriceAsync(SchoolBooking booking, IReadOnlyList<EducationalWorkshop> workshops, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(booking);
        ArgumentNullException.ThrowIfNull(workshops);
        return PriceCoreAsync(booking, workshops, cancellationToken);
    }

    /// <summary>Stores the workshops of a booking, one line each at the price the workshop has now.</summary>
    /// <param name="booking">The booking.</param>
    /// <param name="workshops">The workshops.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are staged.</returns>
    public Task StoreWorkshopsAsync(SchoolBooking booking, IReadOnlyList<EducationalWorkshop> workshops, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(booking);
        ArgumentNullException.ThrowIfNull(workshops);
        return StoreCoreAsync(booking, workshops, cancellationToken);
    }

    /// <summary>Removes the workshops of a booking.</summary>
    /// <param name="bookingId">The booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are staged for removal.</returns>
    public async Task RemoveWorkshopsAsync(Guid bookingId, CancellationToken cancellationToken)
    {
        var existing = await lines.ListAsync(l => l.SchoolBookingId == bookingId, cancellationToken).ConfigureAwait(false);
        foreach (var line in existing)
        {
            lines.Remove(line);
        }
    }

    /// <summary>Checks that a customer contact exists in the company.</summary>
    /// <param name="contactId">The contact, if one was given.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the contact is known.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The contact does not exist.</exception>
    public async Task EnsureContactAsync(Guid? contactId, CancellationToken cancellationToken)
    {
        if (contactId is { } id && !await contacts.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw AdventureParksErrors.ContactSelection();
        }
    }

    private async Task<IReadOnlyList<EducationalWorkshop>> ResolveCoreAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var available = (await catalogue.AllAsync(cancellationToken).ConfigureAwait(false))
            .Where(w => w.IsActive)
            .ToDictionary(w => w.Id);
        var selected = new List<EducationalWorkshop>();
        foreach (var id in ids.Distinct())
        {
            selected.Add(available.GetValueOrDefault(id) ?? throw AdventureParksErrors.WorkshopNotAvailable(id));
        }

        return selected;
    }

    private async Task<SchoolQuote> QuoteCoreAsync(
        int payingStudents,
        int disabledStudents,
        int accompanyingTeachers,
        IEnumerable<EducationalWorkshop> workshops,
        CancellationToken cancellationToken)
    {
        var park = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        return new SchoolQuoteCalculator(park.TeacherFreeRatio, park.TeacherFreePerDisabled)
            .Quote(payingStudents, disabledStudents, accompanyingTeachers, workshops.Select(w => w.PricePerStudent));
    }

    private async Task PriceCoreAsync(SchoolBooking booking, IReadOnlyList<EducationalWorkshop> workshops, CancellationToken cancellationToken)
    {
        booking.ApplyQuote(await QuoteCoreAsync(booking.PayingStudents, booking.DisabledStudents, booking.AccompanyingTeachers, workshops, cancellationToken).ConfigureAwait(false));
        if (!booking.PicnicReserved)
        {
            return;
        }

        var day = booking.VisitDate;
        var id = booking.Id;
        var others = await bookings.ListAsync(b => b.VisitDate == day && b.PicnicReserved && b.Id != id, cancellationToken).ConfigureAwait(false);
        var taken = others.Sum(b => b.PicnicSeats);
        var capacity = (await settings.GetAsync(cancellationToken).ConfigureAwait(false)).PicnicCapacity;
        if (taken + booking.PicnicSeats > capacity)
        {
            throw AdventureParksErrors.PicnicFull(capacity, taken, booking.PicnicSeats);
        }
    }

    private async Task StoreCoreAsync(SchoolBooking booking, IReadOnlyList<EducationalWorkshop> workshops, CancellationToken cancellationToken)
    {
        foreach (var workshop in workshops)
        {
            await lines.AddAsync(new SchoolBookingWorkshop(booking.Id, workshop.Id, booking.PayingStudents, workshop.PricePerStudent), cancellationToken).ConfigureAwait(false);
        }
    }
}

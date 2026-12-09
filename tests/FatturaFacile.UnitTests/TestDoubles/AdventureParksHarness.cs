// <copyright file="AdventureParksHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.DailyChecks;
using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Application.AdventureParks.SchoolBookings;
using FatturaFacile.Application.AdventureParks.Slots;
using FatturaFacile.Application.AdventureParks.Tickets;
using FatturaFacile.Application.AdventureParks.Waivers;
using FatturaFacile.Application.AdventureParks.Workshops;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The adventure parks over in-memory stores, on Monday 15 June 2026 at 09:00 UTC.
/// </summary>
public sealed class AdventureParksHarness
{
    public AdventureParksHarness()
    {
        Clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc));
        Tenants.SetupGet(t => t.TenantId).Returns(TenantId);
        UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Callback(() => Saves++).ReturnsAsync(1);
        Serials = new FakePpeSerialRegistry(Assets);
        Lookup = new PpeLookup(Assets);
        Registrar = new PpeRegistrar(Assets);
        Checks = new DailyCheckReader(DailyChecks);
        Catalogue = new WorkshopCatalogue(Workshops);
        Settings = new ParkSettingsReader(Configs);
        Slotting = new SlotLookup(Slots);
        Availability = new SlotAvailability(Slotting, Assets, Tickets, Lines, Settings);
        Reader = new TicketReader(Tickets, Lines, Participants, Assignments, Assets, Waivers);
        SchoolReader = new SchoolBookingReader(SchoolBookings, SchoolWorkshops, Workshops);
        Planner = new SchoolBookingPlanner(Catalogue, Settings, SchoolBookings, SchoolWorkshops, Contacts);
        Access = new WaiverAccess(new InMemoryCrossTenantReader<Ticket>(Tickets), Reader, TenantRecords, Tenants.Object);
    }

    public static DateOnly Today { get; } = new(2026, 6, 15);

    public Guid TenantId { get; } = Guid.CreateVersion7();

    public int Saves { get; private set; }

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<ITenantProvider> Tenants { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<IPpeUsageChecker> PpeUsage { get; } = new();

    public Mock<IWorkshopUsageChecker> WorkshopUsage { get; } = new();

    public FakeQueryExecutor Executor { get; } = new();

    public InMemoryRepository<PpeAsset> Assets { get; } = new();

    public InMemoryRepository<PpeInspectionLog> Inspections { get; } = new();

    public InMemoryRepository<DailyCourseCheck> DailyChecks { get; } = new();

    public InMemoryRepository<EducationalWorkshop> Workshops { get; } = new();

    public InMemoryRepository<SlotTemplate> Slots { get; } = new();

    public InMemoryRepository<Ticket> Tickets { get; } = new();

    public InMemoryRepository<TicketLine> Lines { get; } = new();

    public InMemoryRepository<TicketParticipant> Participants { get; } = new();

    public InMemoryRepository<TicketPpeAssignment> Assignments { get; } = new();

    public InMemoryRepository<SafetyWaiver> Waivers { get; } = new();

    public InMemoryRepository<ParkConfig> Configs { get; } = new();

    public InMemoryRepository<SchoolBooking> SchoolBookings { get; } = new();

    public InMemoryRepository<SchoolBookingWorkshop> SchoolWorkshops { get; } = new();

    public InMemoryRepository<WaiverTemplate> Templates { get; } = new();

    public InMemoryRepository<Contact> Contacts { get; } = new();

    public InMemoryRepository<Tenant> TenantRecords { get; } = new();

    public FakePpeSerialRegistry Serials { get; }

    public PpeLookup Lookup { get; }

    public PpeRegistrar Registrar { get; }

    public DailyCheckReader Checks { get; }

    public WorkshopCatalogue Catalogue { get; }

    public ParkSettingsReader Settings { get; }

    public SlotLookup Slotting { get; }

    public SlotAvailability Availability { get; }

    public TicketReader Reader { get; }

    public SchoolBookingReader SchoolReader { get; }

    public SchoolBookingPlanner Planner { get; }

    public WaiverAccess Access { get; }

    public static Action<PpeAsset> Sized(string size, string? status = null, DateOnly? nextInspection = null) =>
        asset =>
        {
            asset.Size = size;
            asset.Status = status ?? asset.Status;
            asset.NextInspectionDueDate = nextInspection ?? asset.NextInspectionDueDate;
        };

    public PpeAsset AddAsset(string serial, string category = PpeCategories.Harness, DateOnly? lifespan = null, Action<PpeAsset>? configure = null)
    {
        var asset = new PpeAsset(serial, category, lifespan ?? new DateOnly(2030, 12, 31));
        asset.AssignTenant(TenantId);
        configure?.Invoke(asset);
        Assets.Items.Add(asset);
        return asset;
    }

    public EducationalWorkshop AddWorkshop(string code, bool own = false, Action<EducationalWorkshop>? configure = null)
    {
        var workshop = new EducationalWorkshop(code)
        {
            DurationMinutes = 90,
            MaxParticipants = 20,
            PricePerStudent = 7m,
            NameTranslations = new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = code + " EN", ["it"] = code + " IT" },
        };
        if (own)
        {
            workshop.AssignTenant(TenantId);
        }

        configure?.Invoke(workshop);
        Workshops.Items.Add(workshop);
        return workshop;
    }

    public SlotTemplate AddSlot(string start = "09:30", string end = "11:30", string colour = "RED", IReadOnlyList<int>? weekdays = null, bool active = true)
    {
        var slot = new SlotTemplate(start, end, colour) { Weekdays = weekdays, IsActive = active };
        slot.AssignTenant(TenantId);
        Slots.Items.Add(slot);
        return slot;
    }

    public Ticket AddTicket(SlotTemplate slot, DateOnly? day = null, string status = TicketStatuses.Booked, int headcount = 2, params (string Size, int Quantity)[] lines)
    {
        var ticket = new Ticket(slot, day ?? Today, "PK-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(), Guid.NewGuid().ToString("N"), "Mario Rossi", headcount);
        ticket.AssignTenant(TenantId);
        Force(ticket, status);
        Tickets.Items.Add(ticket);
        foreach (var (size, quantity) in lines)
        {
            Lines.Items.Add(new TicketLine(ticket.Id, size, quantity));
        }

        return ticket;
    }

    public TicketParticipant AddParticipant(Ticket ticket, string name = "Visitor", string? size = PpeSizes.Adult, bool signer = false)
    {
        var participant = new TicketParticipant(ticket.Id, name) { Size = size, IsSigner = signer };
        participant.AssignTenant(TenantId);
        Participants.Items.Add(participant);
        return participant;
    }

    public SafetyWaiver AddWaiver(Ticket ticket)
    {
        var waiver = new SafetyWaiver(ticket.Id, "Signer", "data:image/png;base64,AA", "v1", new DateTime(2026, 6, 15, 8, 0, 0, DateTimeKind.Utc));
        waiver.AssignTenant(TenantId);
        Waivers.Items.Add(waiver);
        return waiver;
    }

    public TicketPpeAssignment AddAssignment(Ticket ticket, TicketParticipant participant, PpeAsset asset, bool returned = false, int minutes = 0)
    {
        var assignment = new TicketPpeAssignment(ticket.Id, participant.Id, asset.Id, new DateTime(2026, 6, 15, 8, 30, 0, DateTimeKind.Utc).AddMinutes(minutes));
        assignment.AssignTenant(TenantId);
        if (returned)
        {
            assignment.Close(new DateTime(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc), 1.5m);
        }

        Assignments.Items.Add(assignment);
        return assignment;
    }

    public SchoolBooking AddSchoolBooking(DateOnly? visit = null, string status = SchoolBookingStatuses.Draft, int paying = 20, bool picnic = false, int seats = 0, params EducationalWorkshop[] workshops)
    {
        var booking = new SchoolBooking("Scuola Manzoni", "UF1234", visit ?? Today, "09:00", "13:00", paying) { PicnicReserved = picnic, CigCode = "ABCDE12345" };
        booking.AssignTenant(TenantId);
        booking.ApplyQuote(new SchoolQuote(0, 0, seats, 100m));
        if (!string.Equals(status, SchoolBookingStatuses.Draft, StringComparison.Ordinal))
        {
            booking.Confirm();
        }

        if (string.Equals(status, SchoolBookingStatuses.Completed, StringComparison.Ordinal))
        {
            booking.Complete();
        }

        SchoolBookings.Items.Add(booking);
        foreach (var workshop in workshops)
        {
            var line = new SchoolBookingWorkshop(booking.Id, workshop.Id, paying, workshop.PricePerStudent);
            line.AssignTenant(TenantId);
            SchoolWorkshops.Items.Add(line);
        }

        return booking;
    }

    public WaiverTemplate AddTemplate(string locale, string title, bool own = false, string version = "v1")
    {
        var template = new WaiverTemplate(version, locale) { Title = title, Paragraphs = [title + " p1"], Rules = [title + " r1"] };
        if (own)
        {
            template.AssignTenant(TenantId);
        }

        Templates.Items.Add(template);
        return template;
    }

    private static void Force(Ticket ticket, string status)
    {
        // Walks the life cycle to the requested state the way the desk would.
        string[] path = [TicketStatuses.WaiverSigned, TicketStatuses.Equipped, TicketStatuses.OnCourse, TicketStatuses.Returned];
        if (string.Equals(status, TicketStatuses.NoShow, StringComparison.Ordinal))
        {
            ticket.MarkNoShow();
            return;
        }

        foreach (var step in path.TakeWhile(_ => !string.Equals(ticket.Status, status, StringComparison.Ordinal) && !string.Equals(status, TicketStatuses.Booked, StringComparison.Ordinal)))
        {
            if (string.Equals(step, TicketStatuses.OnCourse, StringComparison.Ordinal) && string.Equals(status, TicketStatuses.Returned, StringComparison.Ordinal))
            {
                continue;
            }

            ticket.TransitionTo(step);
        }
    }
}

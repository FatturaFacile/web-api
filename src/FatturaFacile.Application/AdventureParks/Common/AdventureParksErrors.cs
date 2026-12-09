// <copyright file="AdventureParksErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AdventureParks.Common;

/// <summary>
/// The problems of the adventure parks.
/// </summary>
public static class AdventureParksErrors
{
    /// <summary>The item does not exist.</summary>
    public const string PpeNotFound = "adventure_parks_ppe_not_found";

    /// <summary>The workshop does not exist.</summary>
    public const string WorkshopNotFound = "adventure_parks_workshop_not_found";

    /// <summary>The serial code is already registered.</summary>
    public const string SerialTaken = "adventure_parks_serial_taken";

    /// <summary>A maximum is below its minimum.</summary>
    public const string RangeInvalid = "adventure_parks_range_invalid";

    /// <summary>The item is out with a visitor.</summary>
    public const string PpeInUse = "ppe_in_use";

    /// <summary>The company already has a workshop with the code.</summary>
    public const string WorkshopCodeTaken = "workshop_code_taken";

    /// <summary>A standard workshop cannot be deleted.</summary>
    public const string WorkshopGlobal = "workshop_global";

    /// <summary>A school booking uses the workshop.</summary>
    public const string WorkshopInUse = "workshop_in_use";

    /// <summary>The slot does not exist.</summary>
    public const string SlotNotFound = "adventure_parks_slot_not_found";

    /// <summary>The slot chosen for a booking does not exist.</summary>
    public const string SlotSelectionInvalid = "adventure_parks_slot_invalid";

    /// <summary>No booking matches the code or the identifier.</summary>
    public const string TicketNotFound = "ticket_not_found";

    /// <summary>The participant is not on the ticket.</summary>
    public const string ParticipantNotFound = "adventure_parks_participant_not_found";

    /// <summary>The slot is not open on the day.</summary>
    public const string SlotClosed = "slot_closed";

    /// <summary>The harnesses of a size are exhausted.</summary>
    public const string SlotSoldOut = "slot_sold_out";

    /// <summary>The slot ends before it starts.</summary>
    public const string SlotInvalid = "slot_invalid";

    /// <summary>The slot has open bookings.</summary>
    public const string SlotHasTickets = "slot_has_tickets";

    /// <summary>No item matches the barcode, or the item is not out on the ticket.</summary>
    public const string BarcodeUnknown = "ppe_not_found";

    /// <summary>The size of the item does not fit the participant.</summary>
    public const string PpeSizeMismatch = "ppe_size_mismatch";

    /// <summary>The participant already holds equipment of the category.</summary>
    public const string PpeAlreadyAssigned = "ppe_already_assigned";

    /// <summary>The ticket has no signed waiver.</summary>
    public const string WaiverMissing = "waiver_missing";

    /// <summary>The school booking does not exist.</summary>
    public const string SchoolBookingNotFound = "adventure_parks_school_booking_not_found";

    /// <summary>The customer contact of a school booking does not exist.</summary>
    public const string ContactSelectionInvalid = "adventure_parks_contact_invalid";

    /// <summary>A workshop of a school booking is unknown or inactive.</summary>
    public const string WorkshopUnavailable = "workshop_not_found";

    /// <summary>The picnic area of the day is full.</summary>
    public const string PicnicCapacityExceeded = "picnic_capacity_exceeded";

    /// <summary>The waiver of the booking is signed already.</summary>
    public const string WaiverAlreadySigned = "waiver_already_signed";

    /// <summary>Builds the unknown slot problem.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Slot() => new(SlotNotFound, "Slot not found.", parameters: null);

    /// <summary>Builds the unknown slot problem of a booking.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException SlotSelection() => new(SlotSelectionInvalid, "slot_id", "The selected slot id is invalid.");

    /// <summary>Builds the unknown booking problem.</summary>
    /// <param name="code">The code or token that was looked up.</param>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Ticket(string? code = null) =>
        new(TicketNotFound, "No booking matches this code.", code is null ? null : Context("code", code));

    /// <summary>Builds the problem of a public link that opens no booking.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException InvalidLink() => new(TicketNotFound, "The booking link is not valid.", parameters: null);

    /// <summary>Builds the problem of a participant who is not on the ticket.</summary>
    /// <param name="participantId">The participant.</param>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Participant(Guid participantId) =>
        new(ParticipantNotFound, "The participant is not on this ticket.", Context("participant_id", participantId));

    /// <summary>Builds the refusal of a slot that is closed on the day.</summary>
    /// <param name="slotId">The slot.</param>
    /// <param name="date">The day.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException Closed(Guid slotId, DateOnly date) =>
        new(SlotClosed, "The slot is not open on that day.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["slot_id"] = slotId, ["date"] = date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) });

    /// <summary>Builds the refusal of a booking that exceeds the harnesses left.</summary>
    /// <param name="size">The size.</param>
    /// <param name="requested">The harnesses asked for.</param>
    /// <param name="remaining">The harnesses left.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException SoldOut(string size, int requested, int remaining) =>
        new(
            SlotSoldOut,
            "Not enough harnesses of this size left in the slot.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["size"] = size, ["requested"] = requested, ["remaining"] = remaining });

    /// <summary>Builds the refusal of a slot that ends before it starts.</summary>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException InvalidSlot() => new(SlotInvalid, "A slot must end after it starts.");

    /// <summary>Builds the refusal to delete a slot with open bookings.</summary>
    /// <param name="slotId">The slot.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException SlotBooked(Guid slotId) =>
        new(SlotHasTickets, "The slot has open bookings and cannot be deleted: deactivate it instead.", Context("slot_id", slotId));

    /// <summary>Builds the refusal of a barcode that matches no item.</summary>
    /// <param name="scanned">The barcode.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException Barcode(string scanned) =>
        new(BarcodeUnknown, "No PPE with this barcode is registered.", Context("barcode", scanned));

    /// <summary>Builds the refusal of a barcode that is not out on the ticket.</summary>
    /// <param name="barcode">The barcode.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException NotOutOnTicket(string barcode) =>
        new(BarcodeUnknown, "This PPE is not out on the ticket.", Context("barcode", barcode));

    /// <summary>Builds the refusal of an item whose size does not fit the participant.</summary>
    /// <param name="serialCode">The item.</param>
    /// <param name="ppeSize">The size of the item.</param>
    /// <param name="participantSize">The size of the participant.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException SizeMismatch(string serialCode, string ppeSize, string? participantSize) =>
        new(
            PpeSizeMismatch,
            "The size of the PPE does not fit the participant.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["serial_code"] = serialCode, ["ppe_size"] = ppeSize, ["participant_size"] = participantSize });

    /// <summary>Builds the refusal of a second item of the same category.</summary>
    /// <param name="category">The category.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException AlreadyAssigned(string category) =>
        new(PpeAlreadyAssigned, "The participant already holds equipment of this category.", Context("category", category));

    /// <summary>Builds the refusal of a briefing before the waiver.</summary>
    /// <param name="bookingCode">The booking.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException NoWaiver(string bookingCode) =>
        new(WaiverMissing, "The briefing follows the signed waiver.", Context("booking_code", bookingCode));

    /// <summary>Builds the unknown item problem.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Ppe() => new(PpeNotFound, "PPE item not found.", parameters: null);

    /// <summary>Builds the unknown workshop problem.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Workshop() => new(WorkshopNotFound, "Workshop not found.", parameters: null);

    /// <summary>Builds the duplicate serial code problem.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Serial() => new(SerialTaken, "serial_code", "The serial code has already been taken.");

    /// <summary>Builds the inverted range problem.</summary>
    /// <param name="field">The maximum field.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Range(string field) => new(RangeInvalid, field, "The maximum must be greater than or equal to the minimum.");

    /// <summary>Builds the refusal to delete a rented item.</summary>
    /// <param name="serialCode">The serial code.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException InUse(string serialCode) =>
        new(PpeInUse, "The PPE is out with a visitor and cannot be deleted.", Context("serial_code", serialCode));

    /// <summary>Builds the duplicate workshop code refusal.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException CodeTaken(string code) => new(WorkshopCodeTaken, "A workshop with this code already exists.", Context("code", code));

    /// <summary>Builds the refusal to delete a standard workshop.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException Global(string code) =>
        new(WorkshopGlobal, "A standard workshop cannot be deleted: change it to get your own copy and deactivate that.", Context("code", code));

    /// <summary>Builds the refusal to delete a booked workshop.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException Booked(string code) => new(WorkshopInUse, "The workshop is used by a school booking.", Context("code", code));

    /// <summary>Builds the unknown school booking problem.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException SchoolBooking() => new(SchoolBookingNotFound, "School booking not found.", parameters: null);

    /// <summary>Builds the unknown customer contact problem of a school booking.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ContactSelection() =>
        new(ContactSelectionInvalid, "customer_contact_id", "The selected customer contact id is invalid.");

    /// <summary>Builds the refusal of a workshop that is unknown or inactive.</summary>
    /// <param name="workshopId">The workshop.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException WorkshopNotAvailable(Guid workshopId) =>
        new(WorkshopUnavailable, "The workshop is not available.", Context("workshop_id", workshopId));

    /// <summary>Builds the refusal of a picnic reservation that does not fit the day.</summary>
    /// <param name="capacity">The seats of the area.</param>
    /// <param name="taken">The seats taken by the other bookings.</param>
    /// <param name="requested">The seats asked for.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException PicnicFull(int capacity, int taken, int requested) =>
        new(
            PicnicCapacityExceeded,
            "The picnic area is full on that day.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["capacity"] = capacity, ["taken"] = taken, ["requested"] = requested });

    /// <summary>Builds the refusal to sign a waiver twice.</summary>
    /// <param name="bookingCode">The booking.</param>
    /// <returns>The exception.</returns>
    public static AdventureParksRuleException AlreadySigned(string bookingCode) =>
        new(WaiverAlreadySigned, "The waiver of this booking is already signed.", Context("booking_code", bookingCode));

    private static Dictionary<string, object?> Context(string key, object value) => new(StringComparer.Ordinal) { [key] = value };
}

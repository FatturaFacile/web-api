// <copyright file="Ticket.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// A booking of a timed slot: the harness sizes it holds in the stock, the visitors who sign the waiver, the PPE handed out and
/// the life cycle at the dressing desk. BOOKED, WAIVER_SIGNED, EQUIPPED, ON_COURSE, RETURNED, with NO_SHOW from BOOKED and
/// WAIVER_SIGNED. A ticket cannot be equipped before a signed waiver covers every participant.
/// </summary>
public sealed class Ticket : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest booking code.</summary>
    public const int BookingCodeMaxLength = 30;

    /// <summary>Length of the public token.</summary>
    public const int PublicTokenLength = 40;

    /// <summary>Longest contact name.</summary>
    public const int ContactNameMaxLength = 150;

    /// <summary>Longest contact e-mail.</summary>
    public const int ContactEmailMaxLength = 190;

    /// <summary>Longest contact phone.</summary>
    public const int ContactPhoneMaxLength = 40;

    /// <summary>
    /// Initializes a new instance of the <see cref="Ticket"/> class.
    /// </summary>
    /// <param name="slot">The slot that was booked: its time and wristband colour are copied.</param>
    /// <param name="slotDate">The day.</param>
    /// <param name="bookingCode">The booking code.</param>
    /// <param name="publicToken">The public token of the waiver link.</param>
    /// <param name="contactName">The contact person.</param>
    /// <param name="headcount">The number of people.</param>
    public Ticket(SlotTemplate slot, DateOnly slotDate, string bookingCode, string publicToken, string contactName, int headcount)
    {
        ArgumentNullException.ThrowIfNull(slot);
        ArgumentException.ThrowIfNullOrWhiteSpace(bookingCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(publicToken);
        ArgumentException.ThrowIfNullOrWhiteSpace(contactName);
        SlotTemplateId = slot.Id;
        BookingCode = bookingCode;
        PublicToken = publicToken;
        SlotDate = slotDate;
        StartTime = slot.StartTime;
        EndTime = slot.EndTime;
        WristbandColor = slot.WristbandColor;
        ContactName = contactName;
        Headcount = headcount;
    }

    private Ticket()
    {
        BookingCode = string.Empty;
        PublicToken = string.Empty;
        StartTime = string.Empty;
        EndTime = string.Empty;
        WristbandColor = string.Empty;
        ContactName = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the slot that was booked (empty once the slot is gone).</summary>
    public Guid? SlotTemplateId { get; }

    /// <summary>Gets the booking code.</summary>
    public string BookingCode { get; }

    /// <summary>Gets the public token.</summary>
    public string PublicToken { get; }

    /// <summary>Gets the day.</summary>
    public DateOnly SlotDate { get; }

    /// <summary>Gets the start of the slot as "HH:mm".</summary>
    public string StartTime { get; }

    /// <summary>Gets the end of the slot as "HH:mm".</summary>
    public string EndTime { get; }

    /// <summary>Gets the wristband colour.</summary>
    public string WristbandColor { get; }

    /// <summary>Gets or sets the contact person.</summary>
    public string ContactName { get; set; }

    /// <summary>Gets or sets the contact e-mail.</summary>
    public string? ContactEmail { get; set; }

    /// <summary>Gets or sets the contact phone.</summary>
    public string? ContactPhone { get; set; }

    /// <summary>Gets the number of people (the signer and the minors).</summary>
    public int Headcount { get; }

    /// <summary>Gets or sets the payment state, one of <see cref="PaymentStatuses"/>.</summary>
    public string PaymentStatus { get; set; } = PaymentStatuses.Pending;

    /// <summary>Gets the state, one of <see cref="TicketStatuses"/>.</summary>
    public string Status { get; private set; } = TicketStatuses.Booked;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Gets the time range of the slot of the ticket.</summary>
    /// <returns>The window.</returns>
    public SlotWindow Window() => SlotWindow.FromTimes(StartTime, EndTime);

    /// <summary>Tells whether the ticket holds harnesses in the stock of its slot (a no-show or a returned ticket does not).</summary>
    /// <returns><see langword="true"/> when it holds stock.</returns>
    public bool HoldsStock() => !TicketStatuses.Released.Contains(Status, StringComparer.Ordinal);

    /// <summary>Tells whether the life cycle allows a change of state.</summary>
    /// <param name="target">One of <see cref="TicketStatuses"/>.</param>
    /// <returns><see langword="true"/> when the change is allowed.</returns>
    public bool CanTransitionTo(string target) => TicketStatuses.CanTransition(Status, target);

    /// <summary>Changes the state.</summary>
    /// <param name="target">One of <see cref="TicketStatuses"/>.</param>
    /// <exception cref="AdventureParksRuleException">The life cycle does not allow the change.</exception>
    public void TransitionTo(string target)
    {
        if (!CanTransitionTo(target))
        {
            throw new AdventureParksRuleException(
                "adventure_parks_invalid_transition",
                $"The ticket cannot go from {Status} to {target}.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = Status, ["to"] = target });
        }

        Status = target;
    }

    /// <summary>
    /// The desk may hand out equipment only after the waiver: a signed waiver that covers every participant.
    /// </summary>
    /// <param name="participantCount">The participants stored for the ticket.</param>
    /// <exception cref="AdventureParksRuleException">The waiver is missing or does not cover everyone.</exception>
    public void AssertWaiverCovers(int participantCount)
    {
        var signed = TicketStatuses.WaiverCovered.Contains(Status, StringComparer.Ordinal);
        if (!signed || participantCount < Headcount)
        {
            throw new AdventureParksRuleException(
                "waiver_missing",
                "A signed waiver covering every participant is required before the equipment is handed out.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["booking_code"] = BookingCode });
        }
    }

    /// <summary>
    /// Records the signed waiver. Every participant must be on the ticket: the headcount of the booking is the signer plus the minors.
    /// </summary>
    /// <param name="participants">The people the waiver covers.</param>
    /// <exception cref="AdventureParksRuleException">The waiver covers another number of people, or the life cycle forbids it.</exception>
    public void MarkWaiverSigned(int participants)
    {
        if (participants != Headcount)
        {
            throw new AdventureParksRuleException(
                "headcount_mismatch",
                string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The waiver covers {participants} people but the ticket has {Headcount}."),
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["expected"] = Headcount, ["given"] = participants });
        }

        TransitionTo(TicketStatuses.WaiverSigned);
    }

    /// <summary>Marks every participant as holding a harness.</summary>
    public void Equip() => TransitionTo(TicketStatuses.Equipped);

    /// <summary>Sends the group on the course.</summary>
    public void StartCourse() => TransitionTo(TicketStatuses.OnCourse);

    /// <summary>Records that the equipment is back.</summary>
    public void MarkReturned() => TransitionTo(TicketStatuses.Returned);

    /// <summary>Records that the group never came.</summary>
    public void MarkNoShow() => TransitionTo(TicketStatuses.NoShow);
}

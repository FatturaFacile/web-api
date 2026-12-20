// <copyright file="PortalAppointment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Portal;

/// <summary>
/// A customer-facing field appointment visible in the customer portal (table "appointments").
/// </summary>
public sealed class PortalAppointment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of short text columns.</summary>
    public const int ShortTextMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="PortalAppointment"/> class.
    /// </summary>
    /// <param name="contactId">The customer contact identifier.</param>
    /// <param name="appointmentNumber">The appointment number.</param>
    /// <param name="title">The appointment title.</param>
    /// <param name="startsAt">The start timestamp.</param>
    public PortalAppointment(Guid contactId, string appointmentNumber, string title, DateTime startsAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(appointmentNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ContactId = contactId;
        AppointmentNumber = appointmentNumber;
        Title = title;
        StartsAt = startsAt;
    }

    /// <summary>Initializes a new instance of the <see cref="PortalAppointment"/> class for the persistence layer.</summary>
    private PortalAppointment()
    {
        AppointmentNumber = string.Empty;
        Title = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the customer contact identifier.</summary>
    public Guid ContactId { get; }

    /// <summary>Gets the appointment number.</summary>
    public string AppointmentNumber { get; }

    /// <summary>Gets the title.</summary>
    public string Title { get; }

    /// <summary>Gets the description, if any.</summary>
    public string? Description { get; private set; }

    /// <summary>Gets the start timestamp.</summary>
    public DateTime StartsAt { get; }

    /// <summary>Gets the end timestamp, if any.</summary>
    public DateTime? EndsAt { get; private set; }

    /// <summary>Gets a value indicating whether the appointment spans the full day.</summary>
    public bool AllDay { get; private set; }

    /// <summary>Gets the site address, if any.</summary>
    public string? Address { get; private set; }

    /// <summary>Gets the customer-visible notes, if any.</summary>
    public string? CustomerNotes { get; private set; }

    /// <summary>Gets the status code, if any.</summary>
    public string? StatusCode { get; private set; }

    /// <summary>Gets the serialized JSON array of assigned technicians, if any.</summary>
    public string? TechniciansJson { get; private set; }

    /// <summary>Gets a value indicating whether the appointment is visible on the portal.</summary>
    public bool IsPortalVisible { get; private set; } = true;

    /// <summary>Gets when the appointment was cancelled, if any.</summary>
    public DateTime? CancelledAt { get; private set; }

    /// <summary>Gets a value indicating whether the appointment is cancelled.</summary>
    public bool IsCancelled => CancelledAt is not null;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Configures schedule and site details.</summary>
    /// <param name="description">The description.</param>
    /// <param name="endsAt">The end timestamp.</param>
    /// <param name="allDay">Whether it is an all-day appointment.</param>
    /// <param name="address">The site address.</param>
    public void SetSchedule(string? description, DateTime? endsAt, bool allDay, string? address)
    {
        Description = description;
        EndsAt = endsAt;
        AllDay = allDay;
        Address = address;
    }

    /// <summary>Configures portal visibility, status, notes, and technicians.</summary>
    /// <param name="customerNotes">The customer-visible notes.</param>
    /// <param name="statusCode">The status code.</param>
    /// <param name="techniciansJson">The JSON array of technicians.</param>
    /// <param name="isPortalVisible">Whether the appointment is visible on the portal.</param>
    public void SetPortalDetails(string? customerNotes, string? statusCode, string? techniciansJson, bool isPortalVisible)
    {
        CustomerNotes = customerNotes;
        StatusCode = statusCode;
        TechniciansJson = techniciansJson;
        IsPortalVisible = isPortalVisible;
    }

    /// <summary>Marks the appointment as cancelled.</summary>
    /// <param name="cancelledAt">When it was cancelled.</param>
    public void Cancel(DateTime cancelledAt) => CancelledAt = cancelledAt;
}

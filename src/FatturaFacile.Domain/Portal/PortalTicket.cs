// <copyright file="PortalTicket.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Portal;

/// <summary>
/// A customer support ticket visible in the customer portal (table "portal_tickets").
/// </summary>
public sealed class PortalTicket : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the subject.</summary>
    public const int SubjectMaxLength = 255;

    /// <summary>The maximum length of the status.</summary>
    public const int StatusMaxLength = 50;

    /// <summary>
    /// Initializes a new instance of the <see cref="PortalTicket"/> class.
    /// </summary>
    /// <param name="contactId">The customer contact identifier.</param>
    /// <param name="subject">The ticket subject.</param>
    /// <param name="status">The ticket status.</param>
    public PortalTicket(Guid contactId, string subject, string status = "open")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        ContactId = contactId;
        Subject = subject;
        Status = status;
    }

    /// <summary>Initializes a new instance of the <see cref="PortalTicket"/> class for the persistence layer.</summary>
    private PortalTicket()
    {
        Subject = string.Empty;
        Status = "open";
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the customer contact identifier.</summary>
    public Guid ContactId { get; }

    /// <summary>Gets the ticket subject.</summary>
    public string Subject { get; }

    /// <summary>Gets the ticket status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the ticket number, if assigned.</summary>
    public string? TicketNumber { get; private set; }

    /// <summary>Gets the ticket description, if any.</summary>
    public string? Description { get; private set; }

    /// <summary>Gets the ticket priority.</summary>
    public string Priority { get; private set; } = "medium";

    /// <summary>Gets the portal support request kind, if any.</summary>
    public string? Kind { get; private set; }

    /// <summary>Gets the serialized JSON of related document identifiers, if any.</summary>
    public string? RelatedJson { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Configures ticket metadata and body details.</summary>
    /// <param name="ticketNumber">The ticket number.</param>
    /// <param name="description">The ticket description.</param>
    /// <param name="priority">The ticket priority.</param>
    /// <param name="kind">The portal request kind.</param>
    /// <param name="relatedJson">Serialized related document identifiers.</param>
    public void SetDetails(
        string? ticketNumber,
        string? description,
        string priority = "medium",
        string? kind = null,
        string? relatedJson = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(priority);
        TicketNumber = ticketNumber;
        Description = description;
        Priority = priority;
        Kind = kind;
        RelatedJson = relatedJson;
    }

    /// <summary>Updates the ticket status.</summary>
    /// <param name="status">The new status.</param>
    public void SetStatus(string status)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        Status = status;
    }
}

// <copyright file="PortalTicketMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Portal;

/// <summary>
/// A message in a <see cref="PortalTicket"/> conversation thread (table "portal_ticket_messages").
/// </summary>
public sealed class PortalTicketMessage : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of short text fields.</summary>
    public const int ShortTextMaxLength = 150;

    /// <summary>
    /// Initializes a new instance of the <see cref="PortalTicketMessage"/> class.
    /// </summary>
    /// <param name="ticketId">The parent ticket identifier.</param>
    /// <param name="authorType">The author type ("customer" or "staff").</param>
    /// <param name="authorName">The author display name, if any.</param>
    /// <param name="message">The message body.</param>
    /// <param name="isInternal">Whether the message is internal-only.</param>
    public PortalTicketMessage(
        Guid ticketId,
        string authorType,
        string? authorName,
        string message,
        bool isInternal = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(authorType);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        TicketId = ticketId;
        AuthorType = authorType;
        AuthorName = authorName;
        Message = message;
        IsInternal = isInternal;
    }

    /// <summary>Initializes a new instance of the <see cref="PortalTicketMessage"/> class for the persistence layer.</summary>
    private PortalTicketMessage()
    {
        AuthorType = "customer";
        Message = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the parent ticket identifier.</summary>
    public Guid TicketId { get; }

    /// <summary>Gets the author type.</summary>
    public string AuthorType { get; }

    /// <summary>Gets the author display name, if any.</summary>
    public string? AuthorName { get; }

    /// <summary>Gets the message body.</summary>
    public string Message { get; }

    /// <summary>Gets a value indicating whether the message is internal-only.</summary>
    public bool IsInternal { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

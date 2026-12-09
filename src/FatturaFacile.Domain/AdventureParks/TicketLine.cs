// <copyright file="TicketLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Harnesses of one size held by a ticket in the stock of its slot.
/// </summary>
public sealed class TicketLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TicketLine"/> class.
    /// </summary>
    /// <param name="ticketId">The ticket.</param>
    /// <param name="size">The harness size.</param>
    /// <param name="quantity">The number of harnesses.</param>
    public TicketLine(Guid ticketId, string size, int quantity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(size);
        TicketId = ticketId;
        Size = size;
        Quantity = quantity;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the ticket.</summary>
    public Guid TicketId { get; }

    /// <summary>Gets the harness size.</summary>
    public string Size { get; }

    /// <summary>Gets the number of harnesses.</summary>
    public int Quantity { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

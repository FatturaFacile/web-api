// <copyright file="TicketParticipant.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// A visitor of a ticket: the adult who signed the waiver or a minor covered by it.
/// </summary>
public sealed class TicketParticipant : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest name.</summary>
    public const int FullNameMaxLength = 150;

    /// <summary>
    /// Initializes a new instance of the <see cref="TicketParticipant"/> class.
    /// </summary>
    /// <param name="ticketId">The ticket.</param>
    /// <param name="fullName">The name.</param>
    public TicketParticipant(Guid ticketId, string fullName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        TicketId = ticketId;
        FullName = fullName;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the ticket.</summary>
    public Guid TicketId { get; }

    /// <summary>Gets or sets the name.</summary>
    public string FullName { get; set; }

    /// <summary>Gets or sets a value indicating whether the visitor is a minor.</summary>
    public bool IsMinor { get; set; }

    /// <summary>Gets or sets a value indicating whether the visitor signed the waiver.</summary>
    public bool IsSigner { get; set; }

    /// <summary>Gets or sets the birth date.</summary>
    public DateOnly? BirthDate { get; set; }

    /// <summary>Gets or sets the height in centimetres.</summary>
    public decimal? HeightCm { get; set; }

    /// <summary>Gets or sets the weight in kilograms.</summary>
    public decimal? WeightKg { get; set; }

    /// <summary>Gets or sets the harness size, one of <see cref="PpeSizes"/>.</summary>
    public string? Size { get; set; }

    /// <summary>Gets or sets the fiscal code.</summary>
    public string? FiscalCode { get; set; }

    /// <summary>Gets or sets the phone.</summary>
    public string? Phone { get; set; }

    /// <summary>Gets or sets the e-mail.</summary>
    public string? Email { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

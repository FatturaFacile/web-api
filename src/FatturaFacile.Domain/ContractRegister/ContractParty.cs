// <copyright file="ContractParty.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractRegister;

/// <summary>
/// A party linked to a contract besides its counterparty: a signatory, a guarantor, a subcontractor and so on (Laravel "ContractParty",
/// table "contract_parties").
/// </summary>
public sealed class ContractParty : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest name or e-mail address.</summary>
    public const int TextMaxLength = 255;

    /// <summary>The longest note.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractParty"/> class.
    /// </summary>
    /// <param name="contractKind">The kind of contract: customer or supplier.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="partyType">What the party points at: contact, supplier, user or external.</param>
    /// <param name="partyId">The contact, supplier or user; none for an external person.</param>
    /// <param name="role">The role of the party on the contract.</param>
    /// <param name="details">The name, the e-mail address and the notes.</param>
    public ContractParty(string contractKind, Guid contractId, string partyType, Guid? partyId, string role, ContractPartyDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        ContractKind = CatalogText.Required(contractKind, ContractAlert.ContractKindMaxLength, nameof(contractKind));
        ContractId = contractId;
        PartyType = ContractPartyTypes.All.Contains(partyType, StringComparer.Ordinal)
            ? partyType
            : throw new ArgumentOutOfRangeException(nameof(partyType), partyType, "Unknown party type.");
        PartyId = partyId;
        Name = CatalogText.Optional(details.Name, TextMaxLength, nameof(details));
        Role = ContractPartyRoles.All.Contains(role, StringComparer.Ordinal)
            ? role
            : throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown party role.");
        Email = CatalogText.Optional(details.Email, TextMaxLength, nameof(details));
        Notes = CatalogText.Optional(details.Notes, NotesMaxLength, nameof(details));
    }

    private ContractParty()
    {
        ContractKind = string.Empty;
        PartyType = string.Empty;
        Role = string.Empty;
    }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the kind of contract: customer or supplier.</summary>
    public string ContractKind { get; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; }

    /// <summary>Gets what the party points at.</summary>
    public string PartyType { get; }

    /// <summary>Gets the contact, supplier or user.</summary>
    public Guid? PartyId { get; }

    /// <summary>Gets the name; for an external person the only one.</summary>
    public string? Name { get; }

    /// <summary>Gets the role of the party on the contract.</summary>
    public string Role { get; }

    /// <summary>Gets the e-mail address.</summary>
    public string? Email { get; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

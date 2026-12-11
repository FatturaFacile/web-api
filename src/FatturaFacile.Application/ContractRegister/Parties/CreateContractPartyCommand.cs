// <copyright file="CreateContractPartyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Parties;

/// <summary>
/// Links a contact, a supplier or a user of the company to a contract with a role, or an external person by name. The same party can
/// hold several roles, but not the same role twice.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
public sealed record CreateContractPartyCommand(string Kind, Guid ContractId) : ICommand<ContractPartyDto>, ITransactionalRequest
{
    /// <summary>Gets what the party points at: contact, supplier, user or external.</summary>
    public Optional<string?> PartyType { get; init; }

    /// <summary>Gets the contact, supplier or user; not allowed for an external person.</summary>
    public Optional<Guid?> PartyId { get; init; }

    /// <summary>Gets the name; required for an external person.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the role on the contract.</summary>
    public Optional<string?> Role { get; init; }

    /// <summary>Gets the e-mail address.</summary>
    public Optional<string?> Email { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}

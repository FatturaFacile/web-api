// <copyright file="ContractPartyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractRegister.Common;

/// <summary>
/// A party linked to a contract as the API returns it.
/// </summary>
/// <param name="Id">The link.</param>
/// <param name="PartyType">What the party points at: contact, supplier, user or external.</param>
/// <param name="PartyId">The contact, supplier or user.</param>
/// <param name="Name">The name resolved from the record the party points at, or the name stored with the link.</param>
/// <param name="Role">The role on the contract.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="Notes">The notes.</param>
public sealed record ContractPartyDto(Guid Id, string PartyType, Guid? PartyId, string? Name, string Role, string? Email, string? Notes);

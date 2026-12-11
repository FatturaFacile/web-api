// <copyright file="DeleteContractPartyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Parties;

/// <summary>
/// Removes the link between a party and a contract; the contact, supplier or user itself is untouched.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="PartyId">The link.</param>
public sealed record DeleteContractPartyCommand(string Kind, Guid ContractId, Guid PartyId) : ICommand<Unit>;

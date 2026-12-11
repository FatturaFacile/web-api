// <copyright file="ListContractPartiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Parties;

/// <summary>
/// Lists the parties linked to a contract, oldest link first, each resolved to a name.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
public sealed record ListContractPartiesQuery(string Kind, Guid ContractId) : IQuery<IReadOnlyList<ContractPartyDto>>;

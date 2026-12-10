// <copyright file="ListContractRoundsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Rounds;

/// <summary>
/// Lists the negotiation rounds of a contract, the latest first.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
public sealed record ListContractRoundsQuery(string Kind, Guid ContractId) : IQuery<IReadOnlyList<ContractRoundDto>>;

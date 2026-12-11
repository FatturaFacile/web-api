// <copyright file="ListContractObligationsOfContractQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// Lists the obligations and milestones of one contract, soonest due first.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
public sealed record ListContractObligationsOfContractQuery(string Kind, Guid ContractId) : IQuery<IReadOnlyList<ContractObligationDto>>;

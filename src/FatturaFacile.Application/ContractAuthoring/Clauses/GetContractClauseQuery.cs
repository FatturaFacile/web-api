// <copyright file="GetContractClauseQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Gets a clause with every version and fallback.
/// </summary>
/// <param name="Id">The clause.</param>
public sealed record GetContractClauseQuery(Guid Id) : IQuery<ContractClauseDto>;

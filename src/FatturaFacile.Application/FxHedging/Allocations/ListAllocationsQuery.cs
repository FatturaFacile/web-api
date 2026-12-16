// <copyright file="ListAllocationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Allocations;

/// <summary>Lists the allocations of a contract, the oldest first.</summary>
/// <param name="ContractId">The contract.</param>
public sealed record ListAllocationsQuery(Guid ContractId) : IQuery<IReadOnlyList<AllocationDto>>;

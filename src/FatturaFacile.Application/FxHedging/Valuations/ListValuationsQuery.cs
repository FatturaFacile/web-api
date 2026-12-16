// <copyright file="ListValuationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Valuations;

/// <summary>Lists the valuation history of a contract, the latest first.</summary>
/// <param name="ContractId">The contract.</param>
public sealed record ListValuationsQuery(Guid ContractId) : IQuery<IReadOnlyList<ValuationDto>>;

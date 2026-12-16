// <copyright file="GetContractQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Gets an FX derivative contract.</summary>
/// <param name="Id">The contract.</param>
public sealed record GetContractQuery(Guid Id) : IQuery<ContractDto>;

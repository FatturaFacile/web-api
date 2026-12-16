// <copyright file="CancelContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Cancels a contract that has no settlements and frees its open allocations.</summary>
/// <param name="Id">The contract.</param>
public sealed record CancelContractCommand(Guid Id) : ICommand<ContractDto>, ITransactionalRequest;

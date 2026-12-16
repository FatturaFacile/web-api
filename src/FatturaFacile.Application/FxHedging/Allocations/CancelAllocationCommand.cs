// <copyright file="CancelAllocationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Allocations;

/// <summary>Cancels an open allocation and frees its notional.</summary>
/// <param name="Id">The allocation.</param>
public sealed record CancelAllocationCommand(Guid Id) : ICommand<AllocationDto>, ITransactionalRequest;

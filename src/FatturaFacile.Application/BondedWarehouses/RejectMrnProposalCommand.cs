// <copyright file="RejectMrnProposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Rejects a proposal: the goods do not enter a bonded warehouse.
/// </summary>
/// <param name="Id">The proposal.</param>
/// <param name="Reason">Why.</param>
public sealed record RejectMrnProposalCommand(Guid Id, string? Reason) : ICommand<MrnLotProposalDto>;

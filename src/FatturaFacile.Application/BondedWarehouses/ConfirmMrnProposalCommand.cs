// <copyright file="ConfirmMrnProposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Confirms a proposal into a warehouse authorization.
/// </summary>
/// <param name="Id">The proposal.</param>
/// <param name="Choices">The choices of the warehouse keeper.</param>
public sealed record ConfirmMrnProposalCommand(Guid Id, ProposalOverrides Choices) : ICommand<ConfirmedMrnLotDto>;

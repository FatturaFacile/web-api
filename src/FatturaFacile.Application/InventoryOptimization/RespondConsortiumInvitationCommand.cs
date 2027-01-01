// <copyright file="RespondConsortiumInvitationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The respond consortium invitation command.</summary>
/// <param name="Id">The id.</param>
/// <param name="Decision">The decision.</param>
public sealed record RespondConsortiumInvitationCommand(Guid Id, string? Decision) : ICommand<ConsortiumMemberDto>, ITransactionalRequest;

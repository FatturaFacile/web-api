// <copyright file="RemoveConsortiumMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The remove consortium member command.</summary>
/// <param name="ConsortiumId">The consortium id.</param>
/// <param name="MemberId">The member id.</param>
public sealed record RemoveConsortiumMemberCommand(Guid ConsortiumId, Guid MemberId) : ICommand<bool>, ITransactionalRequest;

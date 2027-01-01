// <copyright file="UpdateConsortiumMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The update consortium member command.</summary>
/// <param name="ConsortiumId">The consortium id.</param>
/// <param name="MemberId">The member id.</param>
/// <param name="SharePct">The share pct.</param>
public sealed record UpdateConsortiumMemberCommand(Guid ConsortiumId, Guid MemberId, decimal? SharePct) : ICommand<ConsortiumMemberDto>, ITransactionalRequest;

// <copyright file="InviteConsortiumMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The invite consortium member command.</summary>
/// <param name="ConsortiumId">The consortium id.</param>
/// <param name="MemberTenantId">The member tenant id.</param>
/// <param name="SharePct">The share pct.</param>
public sealed record InviteConsortiumMemberCommand(Guid ConsortiumId, Guid? MemberTenantId, decimal? SharePct) : ICommand<ConsortiumMemberDto>, ITransactionalRequest;

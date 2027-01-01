// <copyright file="ListConsortiumInvitationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list consortium invitations query.</summary>
public sealed record ListConsortiumInvitationsQuery : IRequest<IReadOnlyList<ConsortiumMemberDto>>;

// <copyright file="RevokeTenantInvitationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Settings.Invitations;

/// <summary>
/// Revokes an invitation: its link stops working.
/// </summary>
/// <param name="Id">The invitation.</param>
public sealed record RevokeTenantInvitationCommand(Guid Id) : IRequest<Guid>;

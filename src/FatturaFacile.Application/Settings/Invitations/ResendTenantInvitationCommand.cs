// <copyright file="ResendTenantInvitationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Settings.Invitations;

/// <summary>
/// Sends an open or expired invitation again with a new link.
/// </summary>
/// <param name="Id">The invitation.</param>
public sealed record ResendTenantInvitationCommand(Guid Id) : IRequest<TenantInvitationDto>;

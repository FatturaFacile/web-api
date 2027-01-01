// <copyright file="CreateTenantInvitationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Settings.Invitations;

/// <summary>
/// Invites an email address; an address with an open invitation gets it renewed.
/// </summary>
/// <param name="Email">The address.</param>
/// <param name="Role">The role given on acceptance, "member" when omitted.</param>
/// <param name="Modules">The module levels given on acceptance.</param>
/// <param name="CustomRoleId">Must be empty: invitations do not carry custom roles.</param>
/// <param name="TeamIds">Must be empty: invitations do not carry teams.</param>
public sealed record CreateTenantInvitationCommand(
    string? Email,
    string? Role,
    IReadOnlyDictionary<string, string?>? Modules,
    string? CustomRoleId,
    IReadOnlyList<string>? TeamIds) : IRequest<TenantInvitationDto>;

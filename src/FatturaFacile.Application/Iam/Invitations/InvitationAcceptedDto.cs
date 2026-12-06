// <copyright file="InvitationAcceptedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Invitations;

/// <summary>
/// The outcome of accepting a tenant invitation.
/// </summary>
/// <param name="TenantId">The tenant the invitee joined.</param>
/// <param name="UserId">The account of the invitee.</param>
/// <param name="Role">The role granted in the tenant.</param>
/// <param name="AccountCreated">Whether the account was created by the acceptance.</param>
public sealed record InvitationAcceptedDto(Guid TenantId, Guid UserId, string Role, bool AccountCreated);

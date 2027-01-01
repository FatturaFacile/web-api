// <copyright file="ListTenantInvitationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Settings.Invitations;

/// <summary>
/// Lists the invitations of the current company, newest first.
/// </summary>
public sealed record ListTenantInvitationsQuery : IRequest<IReadOnlyList<TenantInvitationDto>>;

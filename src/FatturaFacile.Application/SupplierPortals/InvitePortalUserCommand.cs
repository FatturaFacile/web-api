// <copyright file="InvitePortalUserCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Invites a portal user.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Name">The name.</param>
/// <param name="Email">The address.</param>
/// <param name="OrgRole">The role.</param>
/// <param name="Locale">The language.</param>
public sealed record InvitePortalUserCommand(Guid SupplierId, string Name, string Email, string OrgRole, string? Locale) : IRequest<PortalUserDto>;

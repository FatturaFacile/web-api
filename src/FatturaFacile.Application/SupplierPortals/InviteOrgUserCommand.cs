// <copyright file="InviteOrgUserCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Invites a colleague.</summary>
/// <param name="Bearer">The supplier session token.</param>
/// <param name="Input">The colleague.</param>
/// <param name="Client">The caller.</param>
public sealed record InviteOrgUserCommand(string? Bearer, OrgUserInput Input, SupplierPortalClient Client) : IRequest<PortalUserDto>;

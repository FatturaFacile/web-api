// <copyright file="UpdateOrgUserCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Changes a colleague.</summary>
/// <param name="Bearer">The supplier session token.</param>
/// <param name="Id">The colleague.</param>
/// <param name="Input">The changes.</param>
/// <param name="Client">The caller.</param>
public sealed record UpdateOrgUserCommand(string? Bearer, Guid Id, OrgUserChangesInput Input, SupplierPortalClient Client) : IRequest<PortalUserDto>;

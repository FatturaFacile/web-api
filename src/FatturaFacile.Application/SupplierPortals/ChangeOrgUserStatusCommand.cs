// <copyright file="ChangeOrgUserStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Suspends or reactivates a colleague.</summary>
/// <param name="Bearer">The supplier session token.</param>
/// <param name="Id">The colleague.</param>
/// <param name="Suspend">True to suspend.</param>
/// <param name="Client">The caller.</param>
public sealed record ChangeOrgUserStatusCommand(string? Bearer, Guid Id, bool Suspend, SupplierPortalClient Client) : IRequest<PortalUserDto>;

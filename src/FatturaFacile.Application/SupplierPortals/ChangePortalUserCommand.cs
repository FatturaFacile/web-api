// <copyright file="ChangePortalUserCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Suspends, reactivates or invites again a portal user.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Action">suspend, reactivate or resend-invitation.</param>
public sealed record ChangePortalUserCommand(Guid Id, string Action) : IRequest<PortalUserDto>;

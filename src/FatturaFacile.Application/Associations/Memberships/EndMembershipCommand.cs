// <copyright file="EndMembershipCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Suspends or ends a membership; its credentials stop working.</summary>
/// <param name="Id">The membership.</param>
/// <param name="Cease">Whether the membership ends for good instead of being suspended.</param>
/// <param name="Reason">Why.</param>
public sealed record EndMembershipCommand(Guid Id, bool Cease, string? Reason)
    : IRequest<MembershipDto>;

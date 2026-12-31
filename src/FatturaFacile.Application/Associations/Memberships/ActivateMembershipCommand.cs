// <copyright file="ActivateMembershipCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Activates a membership: card number, QR, registry type and fee.</summary>
/// <param name="Id">The membership.</param>
public sealed record ActivateMembershipCommand(Guid Id)
    : IRequest<MembershipDto>;

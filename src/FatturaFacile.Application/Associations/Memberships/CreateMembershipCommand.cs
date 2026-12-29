// <copyright file="CreateMembershipCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Opens a membership for a person.</summary>
/// <param name="Fields">The values.</param>
public sealed record CreateMembershipCommand(MembershipFields Fields)
    : IRequest<MembershipDto>;

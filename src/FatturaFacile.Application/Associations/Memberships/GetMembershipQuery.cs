// <copyright file="GetMembershipQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Shows a membership.</summary>
/// <param name="Id">The membership.</param>
public sealed record GetMembershipQuery(Guid Id)
    : IRequest<MembershipDto>;

// <copyright file="RenewMembershipCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Opens the membership of a following year with the same card number.</summary>
/// <param name="Id">The membership to renew.</param>
/// <param name="Fields">The values.</param>
public sealed record RenewMembershipCommand(Guid Id, MembershipRenewalFields Fields)
    : IRequest<MembershipDto>;

// <copyright file="RevokeAuthorizationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.MemberArea;
using MediatR;

namespace FatturaFacile.Application.Associations.Guardians;

/// <summary>Revokes an authorization of a minor.</summary>
/// <param name="AuthorizationId">The authorization.</param>
public sealed record RevokeAuthorizationCommand(Guid AuthorizationId) : IRequest<AreaAuthorizationDto>;

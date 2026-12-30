// <copyright file="GetAuthorizationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// One authorization.
/// </summary>
/// <param name="Id">The authorization.</param>
public sealed record GetAuthorizationQuery(Guid Id) : IRequest<AuthorizationDto>;

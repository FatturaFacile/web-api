// <copyright file="GetRmaAuthorizationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// Gets a return with its lines, history and linked documents ("GET /api/v1/rma-engine/rmas/{id}").
/// </summary>
/// <param name="Id">The return.</param>
public sealed record GetRmaAuthorizationQuery(Guid Id) : IQuery<RmaAuthorizationDto>;

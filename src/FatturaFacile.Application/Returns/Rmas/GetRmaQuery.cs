// <copyright file="GetRmaQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Gets a return authorisation with its lines ("GET /api/v1/returns/rmas/{id}").
/// </summary>
/// <param name="Id">The return.</param>
public sealed record GetRmaQuery(Guid Id) : IQuery<RmaDto>;

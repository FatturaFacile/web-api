// <copyright file="ListNetworkConsentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>As an affiliate, lists the parent bodies and the consents given.</summary>
/// <param name="Grid">The page.</param>
public sealed record ListNetworkConsentsQuery(GridRequest Grid)
    : IRequest<GridResult<NetworkLinkDto>>;

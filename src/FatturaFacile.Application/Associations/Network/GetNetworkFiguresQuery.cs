// <copyright file="GetNetworkFiguresQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>As a parent body, reads the figures of the affiliates that gave consent.</summary>
public sealed record GetNetworkFiguresQuery : IRequest<NetworkFiguresDto>;

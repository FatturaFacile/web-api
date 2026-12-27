// <copyright file="GetConnectorHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>The probes of a connector.</summary>
/// <param name="Key">The connector.</param>
/// <param name="Window">The window.</param>
public sealed record GetConnectorHistoryQuery(string Key, ProfilerWindow Window) : IRequest<ConnectorHistoryDto>;

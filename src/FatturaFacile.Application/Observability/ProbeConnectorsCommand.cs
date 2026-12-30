// <copyright file="ProbeConnectorsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Probes one or all connectors now.</summary>
/// <param name="Key">The connector, or all.</param>
public sealed record ProbeConnectorsCommand(string? Key) : IRequest<IReadOnlyList<ConnectorDto>>;

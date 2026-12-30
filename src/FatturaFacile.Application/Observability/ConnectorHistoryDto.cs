// <copyright file="ConnectorHistoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A connector with its individual probes.</summary>
/// <param name="Connector">The connector.</param>
/// <param name="Checks">The probes, oldest first.</param>
public sealed record ConnectorHistoryDto(ConnectorDto Connector, IReadOnlyList<ConnectorCheckDto> Checks);

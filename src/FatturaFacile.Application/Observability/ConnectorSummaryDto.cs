// <copyright file="ConnectorSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The connectors as every company sees them.</summary>
/// <param name="Overall">The worst state.</param>
/// <param name="CheckedAt">The latest probe.</param>
/// <param name="Connectors">The connectors.</param>
public sealed record ConnectorSummaryDto(string Overall, DateTime? CheckedAt, IReadOnlyList<ConnectorDto> Connectors);

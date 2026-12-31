// <copyright file="GetConnectorSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>The connectors as every company sees them.</summary>
public sealed record GetConnectorSummaryQuery : IRequest<ConnectorSummaryDto>;

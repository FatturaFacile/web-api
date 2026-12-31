// <copyright file="ListEventSchemasQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Outbox.Catalog;

/// <summary>The event catalog, by type and version.</summary>
public sealed record ListEventSchemasQuery : IRequest<IReadOnlyList<EventSchemaSummaryDto>>;

// <copyright file="ListIncidentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>The newest incidents.</summary>
/// <param name="Status">"active", "open", "acknowledged" or "resolved".</param>
/// <param name="Severity">The severity.</param>
/// <param name="TenantId">The company.</param>
public sealed record ListIncidentsQuery(string? Status, string? Severity, string? TenantId) : IRequest<IReadOnlyList<AlertIncidentDto>>;

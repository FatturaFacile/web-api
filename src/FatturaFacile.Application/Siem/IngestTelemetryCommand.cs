// <copyright file="IngestTelemetryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Stores a batch of reported errors.</summary>
/// <param name="Errors">The errors.</param>
/// <param name="TenantId">The tenant, <see langword="null"/> before sign-in.</param>
/// <param name="ClientsOnly">Whether only client components are accepted (anonymous reports).</param>
public sealed record IngestTelemetryCommand(IReadOnlyList<TelemetryEntry>? Errors, Guid? TenantId, bool ClientsOnly) : IRequest<int>;

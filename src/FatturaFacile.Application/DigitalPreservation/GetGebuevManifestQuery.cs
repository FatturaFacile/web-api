// <copyright file="GetGebuevManifestQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Reads the GeBueV manifest of a sealed Swiss batch.</summary>
/// <param name="Id">The batch.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record GetGebuevManifestQuery(Guid Id, string? IpAddress) : IRequest<GebuevManifestDto>;

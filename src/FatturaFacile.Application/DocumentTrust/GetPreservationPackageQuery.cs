// <copyright file="GetPreservationPackageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Reads a preservation package with its documents and writes the reading in the access log.</summary>
/// <param name="Id">The package.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record GetPreservationPackageQuery(Guid Id, string? IpAddress) : IRequest<PreservationPackageDto>;

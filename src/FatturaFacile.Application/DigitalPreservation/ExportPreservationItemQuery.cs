// <copyright file="ExportPreservationItemQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Exports one document of a sealed batch as a distribution package: the file, its description and its Merkle proof.</summary>
/// <param name="Id">The document.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record ExportPreservationItemQuery(Guid Id, string? IpAddress) : IRequest<PreservationExportDto>;

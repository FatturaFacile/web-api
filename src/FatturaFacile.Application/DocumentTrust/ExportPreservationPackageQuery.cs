// <copyright file="ExportPreservationPackageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Exports a closed package as a ZIP archive, after an integrity check, and writes the export in the access log.</summary>
/// <param name="Id">The package.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record ExportPreservationPackageQuery(Guid Id, string? IpAddress) : IRequest<PreservationExportDto>;

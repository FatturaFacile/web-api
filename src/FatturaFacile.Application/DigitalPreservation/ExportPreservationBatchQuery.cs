// <copyright file="ExportPreservationBatchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Exports a sealed batch as its distribution package (PDD), a ZIP archive.</summary>
/// <param name="Id">The batch.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record ExportPreservationBatchQuery(Guid Id, string? IpAddress) : IRequest<PreservationExportDto>;

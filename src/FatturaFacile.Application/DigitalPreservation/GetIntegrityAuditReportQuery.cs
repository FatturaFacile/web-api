// <copyright file="GetIntegrityAuditReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Reads the integrity audit report of a sealed batch.</summary>
/// <param name="Id">The batch.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record GetIntegrityAuditReportQuery(Guid Id, string? IpAddress) : IRequest<IntegrityAuditReportDto>;

// <copyright file="GetPreservationBatchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Reads a batch with its documents.</summary>
/// <param name="Id">The batch.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record GetPreservationBatchQuery(Guid Id, string? IpAddress) : IRequest<PreservationBatchDto>;

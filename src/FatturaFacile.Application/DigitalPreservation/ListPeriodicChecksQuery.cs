// <copyright file="ListPeriodicChecksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Lists the periodic checks of a batch, newest first.</summary>
/// <param name="BatchId">The batch.</param>
public sealed record ListPeriodicChecksQuery(Guid BatchId) : IRequest<IReadOnlyList<PreservationPeriodicCheckDto>>;

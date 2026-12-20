// <copyright file="RunPeriodicCheckCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Runs a periodic integrity check of a sealed batch and keeps its outcome.</summary>
/// <param name="BatchId">The batch.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record RunPeriodicCheckCommand(Guid BatchId, string? IpAddress) : ICommand<PreservationPeriodicCheckDto>, ITransactionalRequest;

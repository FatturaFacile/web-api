// <copyright file="VerifyPreservationBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Checks a sealed batch: its manifest, its files and its Merkle root.</summary>
/// <param name="Id">The batch.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record VerifyPreservationBatchCommand(Guid Id, string? IpAddress) : ICommand<PreservationBatchVerificationDto>, ITransactionalRequest;

// <copyright file="VerifyPreservationItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Checks one document of a sealed batch: its file in the vault and its place in the Merkle tree.</summary>
/// <param name="Id">The document.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record VerifyPreservationItemCommand(Guid Id, string? IpAddress) : ICommand<PreservationItemVerificationDto>, ITransactionalRequest;

// <copyright file="GetPreservationItemProofQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Reads the Merkle proof of a document of a sealed batch.</summary>
/// <param name="Id">The document.</param>
public sealed record GetPreservationItemProofQuery(Guid Id) : IRequest<PreservationMerkleProofDto>;

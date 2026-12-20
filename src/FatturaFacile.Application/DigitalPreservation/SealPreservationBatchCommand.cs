// <copyright file="SealPreservationBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Seals a draft batch: its package is closed (manifest, retention, time stamp), the files are hashed into a Merkle root and the batch is chained to the previous one.</summary>
/// <param name="Id">The batch.</param>
public sealed record SealPreservationBatchCommand(Guid Id) : ICommand<PreservationBatchDto>, ITransactionalRequest;

// <copyright file="DispatchPreservationBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Hands a sealed batch to the external conservator.</summary>
/// <param name="Id">The batch.</param>
public sealed record DispatchPreservationBatchCommand(Guid Id) : ICommand<PreservationBatchDto>, ITransactionalRequest;

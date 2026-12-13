// <copyright file="CancelSddBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Cancels a batch that was not sent to the bank.</summary>
/// <param name="Id">The batch.</param>
public sealed record CancelSddBatchCommand(Guid Id) : ICommand<SddCollectionBatchDto>, ITransactionalRequest;

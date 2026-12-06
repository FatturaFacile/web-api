// <copyright file="CancelPayableBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Cancels a batch that was not executed: its items are free again.
/// </summary>
/// <param name="BatchId">The batch.</param>
public sealed record CancelPayableBatchCommand(Guid BatchId) : ICommand<PayableBatchDto>, ITransactionalRequest;

// <copyright file="SubmitPayableBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Sends a draft batch to the CFO for approval.
/// </summary>
/// <param name="BatchId">The batch.</param>
public sealed record SubmitPayableBatchCommand(Guid BatchId) : ICommand<PayableBatchDto>, ITransactionalRequest;

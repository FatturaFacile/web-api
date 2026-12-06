// <copyright file="ExecutePayableBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Executes an approved batch: the items become paid and the cash discount is recorded.
/// </summary>
/// <param name="BatchId">The batch.</param>
public sealed record ExecutePayableBatchCommand(Guid BatchId) : ICommand<PayableBatchDto>, ITransactionalRequest;

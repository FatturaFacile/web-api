// <copyright file="UnmatchSmartLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Takes back the reconciliation of a line.</summary>
/// <param name="LineId">The line.</param>
public sealed record UnmatchSmartLineCommand(Guid LineId) : ICommand<SmartLineDto>, ITransactionalRequest;

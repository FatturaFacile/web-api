// <copyright file="RefreshSmartLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Recomputes the proposals of one line.</summary>
/// <param name="LineId">The line.</param>
public sealed record RefreshSmartLineCommand(Guid LineId) : ICommand<SmartLineDto>, ITransactionalRequest;

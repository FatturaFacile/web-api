// <copyright file="ExportRibaBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Writes and freezes the CBI flat file of an approved Ri.Ba. batch. Nothing is sent to the bank: the receipts become presented, and
/// their outcome is recorded one by one.
/// </summary>
/// <param name="BatchId">The payment batch.</param>
public sealed record ExportRibaBatchCommand(Guid BatchId) : ICommand<RibaPresentationDto>, ITransactionalRequest;

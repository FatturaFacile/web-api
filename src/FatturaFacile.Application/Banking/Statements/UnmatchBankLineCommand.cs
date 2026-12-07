// <copyright file="UnmatchBankLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Undoes the reconciliation of a statement line ("POST /api/v1/banking/statements/lines/{lineId}/unmatch"): the payments the
/// line booked are removed and their ledger entries reversed.
/// </summary>
/// <param name="LineId">The line.</param>
public sealed record UnmatchBankLineCommand(Guid LineId) : ICommand<BankStatementLineDto>, ITransactionalRequest;

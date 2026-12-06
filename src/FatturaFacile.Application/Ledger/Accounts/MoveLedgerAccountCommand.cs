// <copyright file="MoveLedgerAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Moves an account under a new parent, or makes it a root account ("POST /api/v1/general-ledger/accounts/{account}/move").
/// </summary>
/// <param name="Id">The account to move.</param>
/// <param name="ParentAccountId">The new parent, or <see langword="null"/> to promote the account to a root.</param>
public sealed record MoveLedgerAccountCommand(Guid Id, Guid? ParentAccountId) : ICommand<LedgerAccountDto>, ITransactionalRequest;

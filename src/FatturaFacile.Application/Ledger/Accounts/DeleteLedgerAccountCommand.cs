// <copyright file="DeleteLedgerAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Deletes an account ("DELETE /api/v1/general-ledger/accounts/{account}"); refused when it carries postings, has sub-accounts or is
/// a default posting account.
/// </summary>
/// <param name="Id">The account to delete.</param>
public sealed record DeleteLedgerAccountCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

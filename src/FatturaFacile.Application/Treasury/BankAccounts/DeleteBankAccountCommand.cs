// <copyright file="DeleteBankAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// Deletes a bank account, softly ("DELETE /api/v1/treasury/bank-accounts/{id}").
/// </summary>
/// <param name="BankAccountId">The bank account.</param>
public sealed record DeleteBankAccountCommand(Guid BankAccountId) : ICommand<Unit>, ITransactionalRequest;

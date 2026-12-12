// <copyright file="GetBankAccountQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// Shows a bank account ("GET /api/v1/treasury/bank-accounts/{id}").
/// </summary>
/// <param name="BankAccountId">The bank account.</param>
public sealed record GetBankAccountQuery(Guid BankAccountId) : IQuery<BankAccountDto>;

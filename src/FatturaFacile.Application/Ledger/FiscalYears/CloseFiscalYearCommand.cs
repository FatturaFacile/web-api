// <copyright file="CloseFiscalYearCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Closes a fiscal year: the result moves to retained earnings, the year is locked and its balances are carried forward.
/// </summary>
/// <param name="Id">The fiscal year identifier.</param>
public sealed record CloseFiscalYearCommand(Guid Id) : ICommand<FinancialClosingRunDto>, ITransactionalRequest;

// <copyright file="RunYearEndCloseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Closes a fiscal year and carries its balances forward (needs "finance.year.close"). Running it again changes nothing.
/// </summary>
/// <param name="Id">The fiscal year.</param>
public sealed record RunYearEndCloseCommand(Guid Id) : ICommand<FinancialClosingRunDto>, ITransactionalRequest;

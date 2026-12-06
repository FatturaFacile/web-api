// <copyright file="CarryForwardFiscalYearCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Carries the balances of a closed fiscal year forward as the opening entry of the next year.
/// </summary>
/// <param name="Id">The fiscal year identifier.</param>
public sealed record CarryForwardFiscalYearCommand(Guid Id) : ICommand<CarryForwardDto>, ITransactionalRequest;

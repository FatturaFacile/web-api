// <copyright file="SoftClosePeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Soft closes an open period (needs "finance.period.lock").
/// </summary>
/// <param name="Id">The period.</param>
public sealed record SoftClosePeriodCommand(Guid Id) : ICommand<AccountingPeriodDto>, ITransactionalRequest;

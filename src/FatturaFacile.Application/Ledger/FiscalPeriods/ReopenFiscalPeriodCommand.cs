// <copyright file="ReopenFiscalPeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Reopens a closed fiscal period; refused with 409 when its fiscal year is closed.
/// </summary>
/// <param name="Id">The fiscal period identifier.</param>
public sealed record ReopenFiscalPeriodCommand(Guid Id) : ICommand<FiscalPeriodDto>, ITransactionalRequest;

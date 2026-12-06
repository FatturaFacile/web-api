// <copyright file="CloseFiscalPeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Closes a fiscal period so that no further journal can be posted to it; refused with 409 while the close checklist has blocking items.
/// </summary>
/// <param name="Id">The fiscal period identifier.</param>
public sealed record CloseFiscalPeriodCommand(Guid Id) : ICommand<FiscalPeriodDto>, ITransactionalRequest;

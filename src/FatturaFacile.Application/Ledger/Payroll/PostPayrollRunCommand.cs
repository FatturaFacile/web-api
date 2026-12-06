// <copyright file="PostPayrollRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// Posts a payroll run that was waiting, or books the reversal of a reopened one (Laravel "PayrollLedgerController@post"). It is not
/// transactional: a refusal keeps its reason on the posting, so the handler saves on its own.
/// </summary>
/// <param name="RunId">The payroll run.</param>
public sealed record PostPayrollRunCommand(Guid RunId) : ICommand<PayrollLedgerPostingDto>;

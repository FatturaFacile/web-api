// <copyright file="GetPayrollLedgerSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// Gets the payroll accounts of the tenant (Laravel "PayrollLedgerController@showSettings"). Needs accounting access.
/// </summary>
public sealed record GetPayrollLedgerSettingsQuery : IQuery<PayrollLedgerSettingsDto>;

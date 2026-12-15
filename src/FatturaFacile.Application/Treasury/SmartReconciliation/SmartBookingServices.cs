// <copyright file="SmartBookingServices.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>The banking services an application of a proposal books through.</summary>
/// <param name="Booker">The payment booker of the statements.</param>
/// <param name="Reconciler">The reconciler of the statements.</param>
/// <param name="BankAccounts">The ledger accounts of the bank accounts.</param>
/// <param name="LedgerAccounts">The configured ledger accounts.</param>
public sealed record SmartBookingServices(
    BankLinePaymentBooker Booker,
    BankLineReconciler Reconciler,
    IBankLedgerAccountResolver BankAccounts,
    TreasuryLedgerAccounts LedgerAccounts);

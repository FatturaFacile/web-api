// <copyright file="PayrollBucket.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// What a payroll run posts to one account: the debit and the credit of every wage type that maps to it.
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
/// <param name="Role">The role of the account, named in the description of the line and in a refusal.</param>
public sealed record PayrollBucket(Guid AccountId, decimal Debit, decimal Credit, string Role);

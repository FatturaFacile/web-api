// <copyright file="AdjustmentLineSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The wish of an elimination: a line on an account of the group chart. A positive net is a debit, a negative one a credit.
/// </summary>
/// <param name="EntityTenantId">The member the line is about, if any.</param>
/// <param name="AccountCode">The account code in the group chart.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="Net">The debit less the credit.</param>
public sealed record AdjustmentLineSpec(Guid? EntityTenantId, string AccountCode, string AccountName, string AccountType, decimal Net);

// <copyright file="IntercompanyManualLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// One line of a manual consolidation adjustment: a debit or a credit on an account of the group chart, in the group currency.
/// </summary>
/// <param name="EntityTenantId">The entity the line is about, if any.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
public sealed record IntercompanyManualLine(Guid? EntityTenantId, string AccountCode, string AccountName, string AccountType, decimal Debit, decimal Credit);

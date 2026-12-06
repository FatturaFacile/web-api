// <copyright file="LedgerExportData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Export;

/// <summary>
/// What a chart of accounts export contains.
/// </summary>
/// <param name="Accounts">The exported accounts, by account code.</param>
/// <param name="Mappings">The mappings whose source account is exported.</param>
/// <param name="AccountsById">Every account of the tenant, to name the parents and the source accounts.</param>
/// <param name="AllMappings">Every mapping of the tenant, to list the targets of each exported account.</param>
/// <param name="Codes">The resolved VAT code and cost center codes.</param>
public sealed record LedgerExportData(
    IReadOnlyList<LedgerAccount> Accounts,
    IReadOnlyList<LedgerAccountMapping> Mappings,
    IReadOnlyDictionary<Guid, LedgerAccount> AccountsById,
    IReadOnlyList<LedgerAccountMapping> AllMappings,
    LedgerReferenceCodes Codes);

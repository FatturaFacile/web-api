// <copyright file="ExportLedgerAccountsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Exports the chart of accounts and its mappings ("GET /api/v1/general-ledger/accounts/export").
/// </summary>
/// <param name="Format">The format: "xlsx" (default), "csv" or "xml"; any other value means "xlsx".</param>
/// <param name="TemplateCode">Filter on the template the accounts were imported from.</param>
/// <param name="IsActive">Filter on the active flag, when the parameter was sent.</param>
public sealed record ExportLedgerAccountsQuery(string? Format = null, string? TemplateCode = null, bool? IsActive = null) : IQuery<LedgerExportFile>;

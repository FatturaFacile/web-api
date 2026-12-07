// <copyright file="ListBankStatementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Lists the bank statements, newest first ("GET /api/v1/banking/statements").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="Status">The status filter (draft, partially_reconciled or reconciled).</param>
/// <param name="SourceFormat">The source format filter (cbi, camt053 or camt054).</param>
/// <param name="Iban">The IBAN filter (at most 34 characters).</param>
public sealed record ListBankStatementsQuery(GridRequest Grid, string? Status = null, string? SourceFormat = null, string? Iban = null)
    : IQuery<GridResult<BankStatementDto>>;

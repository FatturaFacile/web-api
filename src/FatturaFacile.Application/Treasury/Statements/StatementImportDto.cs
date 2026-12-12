// <copyright file="StatementImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// The summary of a statement import ("POST /api/v1/treasury/statement-imports").
/// </summary>
/// <param name="StatementId">The stored statement.</param>
/// <param name="Format">The format the file was read as.</param>
/// <param name="AccountIban">The IBAN of the account of the statement.</param>
/// <param name="Currency">The currency.</param>
/// <param name="StatementDate">The date of the statement.</param>
/// <param name="OpeningBalance">The opening balance, when the file states it.</param>
/// <param name="ClosingBalance">The closing balance, when the file states it.</param>
/// <param name="Entries">The movements of the file, the ones skipped as duplicates included.</param>
/// <param name="Stored">The movements stored.</param>
/// <param name="Duplicates">The movements skipped because they had been imported before.</param>
/// <param name="Reconciled">The movements the automatic reconciliation matched.</param>
/// <param name="Unmatched">The movements still to reconcile.</param>
/// <param name="Status">The status of the statement.</param>
public sealed record StatementImportDto(
    Guid StatementId,
    string Format,
    string AccountIban,
    string Currency,
    DateOnly StatementDate,
    [property: FixedScaleDecimal(2)] decimal? OpeningBalance,
    [property: FixedScaleDecimal(2)] decimal? ClosingBalance,
    int Entries,
    int Stored,
    int Duplicates,
    int Reconciled,
    int Unmatched,
    string Status);

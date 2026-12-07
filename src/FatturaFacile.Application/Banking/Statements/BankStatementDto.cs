// <copyright file="BankStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// A bank statement (Laravel "BankStatementResource"); the lines and the reconciled count are only filled when the statement is
/// shown, imported or reconciled.
/// </summary>
/// <param name="Id">The statement identifier.</param>
/// <param name="SourceFormat">The format of the file.</param>
/// <param name="AccountIban">The IBAN of the account.</param>
/// <param name="StatementDate">The date of the statement.</param>
/// <param name="OpeningBalance">The opening balance.</param>
/// <param name="ClosingBalance">The closing balance.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalEntries">The number of lines stored.</param>
/// <param name="DuplicateLines">The number of lines skipped as duplicates.</param>
/// <param name="TotalCredits">The sum of the credits.</param>
/// <param name="TotalDebits">The sum of the debits.</param>
/// <param name="Status">The reconciliation status.</param>
/// <param name="BankAccountId">The bank account the statement is filed under.</param>
/// <param name="CreatedAt">The import timestamp.</param>
/// <param name="ReconciledEntries">The number of reconciled lines.</param>
/// <param name="Lines">The lines.</param>
public sealed record BankStatementDto(
    Guid Id,
    string SourceFormat,
    string AccountIban,
    DateOnly StatementDate,
    [property: FixedScaleDecimal(2)] decimal? OpeningBalance,
    [property: FixedScaleDecimal(2)] decimal? ClosingBalance,
    string Currency,
    int TotalEntries,
    int DuplicateLines,
    [property: FixedScaleDecimal(2)] decimal TotalCredits,
    [property: FixedScaleDecimal(2)] decimal TotalDebits,
    string Status,
    Guid? BankAccountId,
    DateTime? CreatedAt,
    int? ReconciledEntries,
    IReadOnlyList<BankStatementLineDto>? Lines);

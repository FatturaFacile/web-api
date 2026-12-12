// <copyright file="TreasuryStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// An imported bank statement as the API shows it (Laravel "BankStatementResource").
/// </summary>
/// <param name="Id">The statement.</param>
/// <param name="BankAccountId">The bank account.</param>
/// <param name="StatementDate">The date of the statement.</param>
/// <param name="Format">The format the statement came in.</param>
/// <param name="OpeningBalance">The opening balance.</param>
/// <param name="ClosingBalance">The closing balance.</param>
/// <param name="TotalDebits">The sum of the debits.</param>
/// <param name="TotalCredits">The sum of the credits.</param>
/// <param name="LinesCount">The number of movements.</param>
/// <param name="ReconciliationStatus">The reconciliation status: draft, partially reconciled or reconciled.</param>
/// <param name="CreatedAt">When the statement was imported.</param>
public sealed record TreasuryStatementDto(
    Guid Id,
    Guid? BankAccountId,
    DateOnly StatementDate,
    string Format,
    decimal? OpeningBalance,
    decimal? ClosingBalance,
    decimal TotalDebits,
    decimal TotalCredits,
    int LinesCount,
    string ReconciliationStatus,
    DateTime? CreatedAt);

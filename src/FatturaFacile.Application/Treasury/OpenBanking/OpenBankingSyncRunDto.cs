// <copyright file="OpenBankingSyncRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>A pull of the movements of an account.</summary>
/// <param name="Id">The run.</param>
/// <param name="ConsentId">The consent.</param>
/// <param name="Driver">The driver.</param>
/// <param name="Status">The status.</param>
/// <param name="FromDate">The first day.</param>
/// <param name="ToDate">The last day.</param>
/// <param name="Fetched">The movements given.</param>
/// <param name="Imported">The movements stored.</param>
/// <param name="Duplicates">The movements stored before.</param>
/// <param name="BankStatementId">The statement.</param>
/// <param name="Error">Why it failed.</param>
/// <param name="StartedAt">When it started.</param>
/// <param name="FinishedAt">When it finished.</param>
public sealed record OpenBankingSyncRunDto(
    Guid Id,
    Guid ConsentId,
    string Driver,
    string Status,
    DateOnly FromDate,
    DateOnly ToDate,
    int Fetched,
    int Imported,
    int Duplicates,
    Guid? BankStatementId,
    string? Error,
    DateTime StartedAt,
    DateTime? FinishedAt);

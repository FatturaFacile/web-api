// <copyright file="Iso20022ImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// The summary of an ISO 20022 statement import ("POST /api/v1/banking/iso20022/import").
/// </summary>
/// <param name="StatementId">The stored statement.</param>
/// <param name="Format">The source format ("camt053" or "camt054").</param>
/// <param name="AccountIban">The IBAN of the account.</param>
/// <param name="Currency">The currency.</param>
/// <param name="StatementDate">The date of the statement.</param>
/// <param name="OpeningBalance">The opening balance.</param>
/// <param name="ClosingBalance">The closing balance.</param>
/// <param name="Entries">The number of lines stored.</param>
/// <param name="Duplicates">The number of lines skipped as duplicates.</param>
/// <param name="Reconciled">The number of lines the automatic reconciliation matched.</param>
public sealed record Iso20022ImportDto(
    Guid StatementId,
    string Format,
    string AccountIban,
    string Currency,
    DateOnly StatementDate,
    [property: FixedScaleDecimal(2)] decimal? OpeningBalance,
    [property: FixedScaleDecimal(2)] decimal? ClosingBalance,
    int Entries,
    int Duplicates,
    int Reconciled);

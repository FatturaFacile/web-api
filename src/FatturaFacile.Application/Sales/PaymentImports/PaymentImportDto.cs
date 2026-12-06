// <copyright file="PaymentImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// An imported bank statement, as the sales API returns it; the credits are left out of the list.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="UserId">The user who uploaded the file.</param>
/// <param name="FileName">The name of the uploaded file.</param>
/// <param name="Format">The format of the file.</param>
/// <param name="TotalEntries">The number of credits found in the file.</param>
/// <param name="MatchedEntries">The number of credits matched to an invoice.</param>
/// <param name="DuplicateEntries">The number of credits skipped because they were imported before.</param>
/// <param name="TotalFees">The bank charges of the imported credits.</param>
/// <param name="CreatedAt">The upload time.</param>
/// <param name="Lines">The credits of the import.</param>
public sealed record PaymentImportDto(
    Guid Id,
    Guid? UserId,
    string FileName,
    string Format,
    int TotalEntries,
    int MatchedEntries,
    int DuplicateEntries,
    decimal TotalFees,
    DateTime? CreatedAt,
    IReadOnlyList<PaymentImportLineDto>? Lines);

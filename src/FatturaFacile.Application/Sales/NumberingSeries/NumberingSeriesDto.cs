// <copyright file="NumberingSeriesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// A numbering series, as the invoicing settings API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="Prefix">The prefix of the formatted number.</param>
/// <param name="Padding">The width the sequential number is padded to.</param>
/// <param name="LastNumber">The last sequential number handed out.</param>
/// <param name="UpdatedAt">The last update time.</param>
public sealed record NumberingSeriesDto(
    Guid Id,
    string DocumentType,
    int FiscalYear,
    string Prefix,
    int Padding,
    int LastNumber,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Gets the sequential number the series hands out next.
    /// </summary>
    public int NextNumber => LastNumber + 1;

    /// <summary>
    /// Gets the next number as the document will show it.
    /// </summary>
    public string NextDocumentNumber => DocumentTypes.FormatNumber(Prefix, FiscalYear, NextNumber, Padding);

    /// <summary>
    /// Gets a value indicating whether the series already handed out a number.
    /// </summary>
    public bool InUse => LastNumber > 0;
}

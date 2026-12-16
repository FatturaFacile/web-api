// <copyright file="BudgetFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>A generated workbook.</summary>
/// <param name="Content">The bytes.</param>
/// <param name="FileName">The file name.</param>
public sealed record BudgetFileDto(ReadOnlyMemory<byte> Content, string FileName)
{
    /// <summary>The media type of the workbooks.</summary>
    public const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
}

// <copyright file="SupplierTermClauseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The cash-discount terms read out of a payment clause.
/// </summary>
/// <param name="SkontoPercentage">The discount percentage, as a two-decimal text.</param>
/// <param name="SkontoDays">The days within which the discount applies.</param>
/// <param name="NetDays">The days of the net payment term, when the clause gives one.</param>
public sealed record SupplierTermClauseDto(string SkontoPercentage, int SkontoDays, int? NetDays);

// <copyright file="SaveItalianVatProRataCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Deduction;

/// <summary>
/// Records the operations of a year and computes the pro-rata.
/// </summary>
public sealed record SaveItalianVatProRataCommand : ICommand<ItalianVatProRataRateDto>, ITransactionalRequest
{
    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the operations that give the right to deduct.</summary>
    public decimal? DeductibleOperations { get; init; }

    /// <summary>Gets all the operations.</summary>
    public decimal? TotalOperations { get; init; }

    /// <summary>Gets a value indicating whether the year is closed with this percentage.</summary>
    public bool? Definitive { get; init; }
}

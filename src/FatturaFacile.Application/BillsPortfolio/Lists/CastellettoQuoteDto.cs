// <copyright file="CastellettoQuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>The castelletto with a simulated list.</summary>
public sealed record CastellettoQuoteDto : CastellettoDto
{
    /// <summary>Initializes a new instance of the <see cref="CastellettoQuoteDto"/> class.</summary>
    /// <param name="snapshot">The castelletto.</param>
    public CastellettoQuoteDto(CastellettoDto snapshot)
        : base(snapshot)
    {
    }

    /// <summary>Gets what the list asks.</summary>
    public decimal RequestedAmount { get; init; }

    /// <summary>Gets a value indicating whether the list fits in the free castelletto.</summary>
    public bool Fits { get; init; }
}

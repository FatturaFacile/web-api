// <copyright file="SaveF24TaxCreditCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Creates the tax credit of a code and year, or replaces its available amount.</summary>
public sealed record SaveF24TaxCreditCommand : ICommand<F24TaxCreditDto>, ITransactionalRequest
{
    /// <summary>Gets the tax code.</summary>
    public Optional<string?> TaxCode { get; init; }

    /// <summary>Gets the reference year.</summary>
    public Optional<string?> ReferenceYear { get; init; }

    /// <summary>Gets the available amount.</summary>
    public Optional<decimal?> AvailableAmount { get; init; }

    /// <summary>Gets where the credit comes from.</summary>
    public Optional<string?> Origin { get; init; }
}

// <copyright file="SaveTaxCreditCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Creates a tax credit, or changes one; a field that is not sent keeps its value.</summary>
public sealed record SaveTaxCreditCommand : ICommand<TaxCreditDto>, ITransactionalRequest
{
    /// <summary>Gets the credit to change; empty to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the codice tributo.</summary>
    public Optional<string?> TaxCode { get; init; }

    /// <summary>Gets the kind of credit.</summary>
    public Optional<string?> CreditType { get; init; }

    /// <summary>Gets the year.</summary>
    public Optional<int?> CreditYear { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the accrued amount.</summary>
    public Optional<decimal?> OriginalAmount { get; init; }

    /// <summary>Gets the first day of use.</summary>
    public Optional<DateOnly?> AvailableFrom { get; init; }

    /// <summary>Gets the last day of use.</summary>
    public Optional<DateOnly?> ExpiresOn { get; init; }
}

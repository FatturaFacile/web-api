// <copyright file="SaveTaxpayerProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Creates or changes the fiscal profile; a field that is not sent keeps its value.</summary>
public sealed record SaveTaxpayerProfileCommand : ICommand<TaxpayerProfileDto>, ITransactionalRequest
{
    /// <summary>Gets the country.</summary>
    public Optional<string?> Country { get; init; }

    /// <summary>Gets the fiscal code.</summary>
    public Optional<string?> FiscalCode { get; init; }

    /// <summary>Gets the VAT number.</summary>
    public Optional<string?> VatNumber { get; init; }

    /// <summary>Gets the taxpayer name.</summary>
    public Optional<string?> TaxpayerName { get; init; }

    /// <summary>Gets the canton.</summary>
    public Optional<string?> CantonCode { get; init; }

    /// <summary>Gets the Swiss VAT method.</summary>
    public Optional<string?> SwissVatMethod { get; init; }

    /// <summary>Gets the Swiss identification number.</summary>
    public Optional<string?> SwissUid { get; init; }

    /// <summary>Gets the overdue tax roll debt.</summary>
    public Optional<decimal?> OverdueTaxRollsAmount { get; init; }

    /// <summary>Gets the debit IBAN.</summary>
    public Optional<string?> DebtorIban { get; init; }

    /// <summary>Gets the INPS registration number.</summary>
    public Optional<string?> InpsMatricola { get; init; }

    /// <summary>Gets the INPS office code.</summary>
    public Optional<string?> InpsOfficeCode { get; init; }

    /// <summary>Gets the INAIL office code.</summary>
    public Optional<string?> InailOfficeCode { get; init; }

    /// <summary>Gets the INAIL position.</summary>
    public Optional<string?> InailPosition { get; init; }
}

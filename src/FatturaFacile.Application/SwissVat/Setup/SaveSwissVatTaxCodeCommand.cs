// <copyright file="SaveSwissVatTaxCodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// Creates a Swiss VAT tax code ("POST /api/v1/swiss-vat/tax-codes", Laravel "StoreSwissVatTaxCodeRequest") or updates the
/// supplied fields of one ("PUT /api/v1/swiss-vat/tax-codes/{id}", "UpdateSwissVatTaxCodeRequest"); the code of a tax code never
/// changes.
/// </summary>
/// <param name="Id">The tax code to update, or <see langword="null"/> to create one.</param>
public sealed record SaveSwissVatTaxCodeCommand(Guid? Id = null) : ICommand<SwissVatTaxCodeDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the code (creation only, at most 40 characters).
    /// </summary>
    public Optional<string?> Code { get; init; }

    /// <summary>
    /// Gets the name (at most 160 characters).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the description (at most 500 characters).
    /// </summary>
    public Optional<string?> Description { get; init; }

    /// <summary>
    /// Gets the rate type.
    /// </summary>
    public Optional<string?> RateType { get; init; }

    /// <summary>
    /// Gets the exemption type.
    /// </summary>
    public Optional<string?> ExemptionType { get; init; }

    /// <summary>
    /// Gets the rate in percent (0 to 100).
    /// </summary>
    public Optional<decimal?> RatePercent { get; init; }

    /// <summary>
    /// Gets the box of the VAT form (at most 10 characters).
    /// </summary>
    public Optional<string?> AfcBox { get; init; }

    /// <summary>
    /// Gets a value indicating whether the code is an acquisition tax code.
    /// </summary>
    public Optional<bool?> IsBezugsteuer { get; init; }

    /// <summary>
    /// Gets a value indicating whether the input tax of the code is deductible.
    /// </summary>
    public Optional<bool?> IsInputTaxDeductible { get; init; }

    /// <summary>
    /// Gets the flat rate sector code (at most 30 characters).
    /// </summary>
    public Optional<string?> SssSectorCode { get; init; }

    /// <summary>
    /// Gets the first day the code applies.
    /// </summary>
    public Optional<DateOnly?> EffectiveFrom { get; init; }

    /// <summary>
    /// Gets the last day the code applies.
    /// </summary>
    public Optional<DateOnly?> EffectiveTo { get; init; }

    /// <summary>
    /// Gets a value indicating whether the code can be used.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }
}

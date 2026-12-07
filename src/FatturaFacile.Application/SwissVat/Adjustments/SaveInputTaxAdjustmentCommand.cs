// <copyright file="SaveInputTaxAdjustmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Adjustments;

/// <summary>
/// Creates an input tax adjustment ("POST /api/v1/swiss-vat/adjustments", Laravel "StoreInputTaxAdjustmentRequest") or updates the
/// supplied fields of a draft ("PUT /api/v1/swiss-vat/adjustments/{id}", "UpdateInputTaxAdjustmentRequest"). The amount is worked
/// out from the original cost and VAT rate when it is not sent.
/// </summary>
/// <param name="Id">The adjustment to update, or <see langword="null"/> to create one.</param>
public sealed record SaveInputTaxAdjustmentCommand(Guid? Id = null) : ICommand<SwissVatAdjustmentDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the adjustment type.
    /// </summary>
    public Optional<string?> AdjustmentType { get; init; }

    /// <summary>
    /// Gets the day the adjustment takes effect.
    /// </summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }

    /// <summary>
    /// Gets the asset category.
    /// </summary>
    public Optional<string?> AssetCategory { get; init; }

    /// <summary>
    /// Gets the description (at most 255 characters).
    /// </summary>
    public Optional<string?> Description { get; init; }

    /// <summary>
    /// Gets the reference document (at most 100 characters).
    /// </summary>
    public Optional<string?> ReferenceDocument { get; init; }

    /// <summary>
    /// Gets the original cost (CHF, greater than zero).
    /// </summary>
    public Optional<decimal?> OriginalCostChf { get; init; }

    /// <summary>
    /// Gets the VAT rate of the original purchase (0 to 100).
    /// </summary>
    public Optional<decimal?> OriginalVatRate { get; init; }

    /// <summary>
    /// Gets the years elapsed since the purchase (0 to 30).
    /// </summary>
    public Optional<int?> YearsElapsed { get; init; }

    /// <summary>
    /// Gets the share of private or exempt use (0 to 100).
    /// </summary>
    public Optional<decimal?> PrivateOrExemptRatio { get; init; }

    /// <summary>
    /// Gets the amount of the adjustment (CHF, greater than zero).
    /// </summary>
    public Optional<decimal?> AdjustmentAmountChf { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }
}

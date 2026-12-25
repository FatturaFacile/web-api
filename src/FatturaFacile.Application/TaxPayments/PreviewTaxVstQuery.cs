// <copyright file="PreviewTaxVstQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Computes the tax and deadlines of a benefit without storing anything.</summary>
public sealed record PreviewTaxVstQuery : IQuery<TaxVstPreviewDto>
{
    /// <summary>Gets the gross benefit.</summary>
    public decimal? GrossAmount { get; init; }

    /// <summary>Gets the due date of the benefit.</summary>
    public DateOnly? DueDate { get; init; }
}

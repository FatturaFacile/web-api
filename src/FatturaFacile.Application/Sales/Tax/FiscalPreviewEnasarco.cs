// <copyright file="FiscalPreviewEnasarco.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The ENASARCO option of the preview request.
/// </summary>
public sealed record FiscalPreviewEnasarco
{
    /// <summary>Gets whether the contribution applies; absent means yes.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets the rate override.</summary>
    public decimal? Rate { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }
}

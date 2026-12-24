// <copyright file="ICrossBorderTaxStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A national compliance strategy; the first one in registration order that supports a case applies.</summary>
public interface ICrossBorderTaxStrategy
{
    /// <summary>Gets the stable identifier returned with the treatment.</summary>
    public string Key { get; }

    /// <summary>Determines whether the strategy handles a case.</summary>
    /// <param name="treatment">The treatment.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    public bool Supports(TaxTreatment treatment);

    /// <summary>Gets the national flags and warnings.</summary>
    /// <param name="treatment">The treatment.</param>
    /// <returns>The additions.</returns>
    public TaxRefinement Refine(TaxTreatment treatment);
}

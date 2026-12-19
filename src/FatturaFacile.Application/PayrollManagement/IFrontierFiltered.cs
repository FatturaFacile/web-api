// <copyright file="IFrontierFiltered.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A request that carries a <see cref="FrontierFilter"/>.</summary>
public interface IFrontierFiltered
{
    /// <summary>Gets the filter.</summary>
    public FrontierFilter Filter { get; }
}

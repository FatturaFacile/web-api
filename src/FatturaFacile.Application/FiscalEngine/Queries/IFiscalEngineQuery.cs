// <copyright file="IFiscalEngineQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// The query string parameters shared by the engine queries (Laravel "FiscalEngineQueryRequest").
/// </summary>
public interface IFiscalEngineQuery
{
    /// <summary>Gets the supply date ("yyyy-MM-dd"; today when absent).</summary>
    public string? On { get; }

    /// <summary>Gets the amount.</summary>
    public string? Amount { get; }

    /// <summary>Gets the rule code.</summary>
    public string? Code { get; }
}

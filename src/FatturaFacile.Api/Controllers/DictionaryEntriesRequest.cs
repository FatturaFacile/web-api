// <copyright file="DictionaryEntriesRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The query string of the dictionary explorer.</summary>
public sealed class DictionaryEntriesRequest
{
    /// <summary>Gets or sets a text searched in keys and texts.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }

    /// <summary>Gets or sets an exact key.</summary>
    [FromQuery(Name = "key")]
    public string? Key { get; set; }

    /// <summary>Gets or sets a module.</summary>
    [FromQuery(Name = "module_scope")]
    public string? ModuleScope { get; set; }

    /// <summary>Gets or sets the only locale.</summary>
    [FromQuery(Name = "locale")]
    public string? Locale { get; set; }

    /// <summary>Gets or sets whether only changed keys are listed ("1" or "true").</summary>
    [FromQuery(Name = "overridden_only")]
    public string? OverriddenOnly { get; set; }

    /// <summary>Gets or sets whether only protected keys are listed ("1" or "true").</summary>
    [FromQuery(Name = "fiscal_protected")]
    public string? FiscalProtected { get; set; }

    /// <summary>Gets or sets the page.</summary>
    [FromQuery(Name = "page")]
    public int? Page { get; set; }

    /// <summary>Gets or sets the page size.</summary>
    [FromQuery(Name = "per_page")]
    public int? PerPage { get; set; }
}

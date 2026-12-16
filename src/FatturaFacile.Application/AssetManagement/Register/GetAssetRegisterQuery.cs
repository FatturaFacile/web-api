// <copyright file="GetAssetRegisterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>The asset register of a year and ledger (Art. 16 DPR 600/73, art. 958c CO).</summary>
public sealed record GetAssetRegisterQuery : IQuery<AssetRegisterReport>
{
    /// <summary>Gets the year.</summary>
    public string? Year { get; init; }

    /// <summary>Gets the ledger (statutory by default).</summary>
    public string? LedgerType { get; init; }

    /// <summary>Gets the format: json (default), csv or pdf.</summary>
    public string? Format { get; init; }

    /// <summary>Gets the jurisdiction: CH or IT; the country of the company by default.</summary>
    public string? Jurisdiction { get; init; }

    /// <summary>Gets the language of the pdf.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets the rows per page (50 by default).</summary>
    public string? PerPage { get; init; }

    /// <summary>Gets the page.</summary>
    public string? Page { get; init; }
}

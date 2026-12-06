// <copyright file="ChartTemplateNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Templates;

/// <summary>
/// An account of a chart template.
/// </summary>
/// <param name="Code">The account code.</param>
/// <param name="Names">The titles by language (it, en, de, fr).</param>
/// <param name="Descriptions">The descriptions by language.</param>
/// <param name="Type">The account type.</param>
/// <param name="NormalBalance">The normal balance.</param>
/// <param name="ParentCode">The code of the parent account, or <see langword="null"/> for a root.</param>
/// <param name="IsPostable">Whether the account receives postings.</param>
/// <param name="ReportingClass">The reporting class.</param>
/// <param name="ReconciliationType">The kind of reconciliation.</param>
/// <param name="OpenItemsEnabled">Whether open items are managed.</param>
/// <param name="AllowedCurrencies">The accepted currencies.</param>
/// <param name="StatutoryCode">The statutory code or reference.</param>
public sealed record ChartTemplateNode(
    string Code,
    IReadOnlyDictionary<string, string> Names,
    IReadOnlyDictionary<string, string> Descriptions,
    string Type,
    string NormalBalance,
    string? ParentCode,
    bool IsPostable,
    string? ReportingClass,
    string? ReconciliationType,
    bool OpenItemsEnabled,
    IReadOnlyList<string>? AllowedCurrencies,
    string? StatutoryCode);

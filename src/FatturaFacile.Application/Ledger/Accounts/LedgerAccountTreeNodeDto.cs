// <copyright file="LedgerAccountTreeNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// A node of the chart of accounts tree (Laravel "GetAccountTreeHandler").
/// </summary>
/// <param name="Id">The account identifier.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account title.</param>
/// <param name="Description">The description.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="NormalBalance">The normal balance.</param>
/// <param name="ParentAccountId">The parent account.</param>
/// <param name="Level">The depth in the tree (1 for a root).</param>
/// <param name="HierarchyPath">The slash-delimited codes from the root.</param>
/// <param name="VatCodeId">The default VAT code.</param>
/// <param name="VatCode">The code of the default VAT code.</param>
/// <param name="DefaultCostCenterId">The default cost center.</param>
/// <param name="DefaultCostCenterCode">The code of the default cost center.</param>
/// <param name="OpenItemsEnabled">Whether open items are managed.</param>
/// <param name="AllowedCurrencies">The accepted currencies.</param>
/// <param name="IsPostable">Whether the account receives postings.</param>
/// <param name="AllowsManualPosting">Whether a user may post by hand.</param>
/// <param name="IsSystem">Whether the account comes from a template.</param>
/// <param name="IsActive">Whether the account is in use.</param>
/// <param name="TemplateCode">The template the account was imported from.</param>
/// <param name="StatutoryCode">The statutory code.</param>
/// <param name="ReportingClass">The reporting class.</param>
/// <param name="ReconciliationType">The kind of reconciliation.</param>
/// <param name="OutgoingMappingsCount">The number of mappings from the account.</param>
/// <param name="IncomingMappingsCount">The number of mappings to the account.</param>
/// <param name="HasPostings">Whether the journal posts to the account.</param>
/// <param name="Children">The sub-accounts, by account code.</param>
public sealed record LedgerAccountTreeNodeDto(
    Guid Id,
    string AccountCode,
    string AccountName,
    string? Description,
    string AccountType,
    string NormalBalance,
    Guid? ParentAccountId,
    int Level,
    string HierarchyPath,
    Guid? VatCodeId,
    string? VatCode,
    Guid? DefaultCostCenterId,
    string? DefaultCostCenterCode,
    bool OpenItemsEnabled,
    IReadOnlyList<string> AllowedCurrencies,
    bool IsPostable,
    bool AllowsManualPosting,
    bool IsSystem,
    bool IsActive,
    string? TemplateCode,
    string? StatutoryCode,
    string? ReportingClass,
    string? ReconciliationType,
    int OutgoingMappingsCount,
    int IncomingMappingsCount,
    bool HasPostings,
    IReadOnlyList<LedgerAccountTreeNodeDto> Children);

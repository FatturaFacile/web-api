// <copyright file="LedgerAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Ledger;

/// <summary>
/// An account of the chart of accounts as the API returns it (Laravel "ChartOfAccountResource").
/// </summary>
/// <param name="Id">The account identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="CompanyId">The owning company.</param>
/// <param name="AccountCode">The account number.</param>
/// <param name="Name">The account title.</param>
/// <param name="AccountName">The account title (alias of <paramref name="Name"/>).</param>
/// <param name="Description">The description.</param>
/// <param name="AccountClass">The account class.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="NormalBalance">The normal balance.</param>
/// <param name="ParentAccountId">The parent account.</param>
/// <param name="Level">The depth in the hierarchy.</param>
/// <param name="HierarchyPath">The slash-delimited codes from the root.</param>
/// <param name="Currency">The currency.</param>
/// <param name="VatCodeId">The default VAT code.</param>
/// <param name="VatCode">The code of the default VAT code.</param>
/// <param name="DefaultCostCenterId">The default cost center.</param>
/// <param name="DefaultCostCenterCode">The code of the default cost center.</param>
/// <param name="OpenItemsEnabled">Whether open items are managed.</param>
/// <param name="AllowedCurrencies">The accepted currencies.</param>
/// <param name="IsPostable">Whether the account receives postings.</param>
/// <param name="IsReconciliationAccount">Whether the account is a reconciliation account.</param>
/// <param name="ReconciliationType">The kind of reconciliation.</param>
/// <param name="AllowsManualPosting">Whether a user may post by hand.</param>
/// <param name="IsCostCenterMandatory">Whether a posting needs a cost center.</param>
/// <param name="IsSystem">Whether the account comes from a template.</param>
/// <param name="IsActive">Whether the account is in use.</param>
/// <param name="TemplateCode">The template the account was imported from.</param>
/// <param name="StatutoryCode">The statutory code.</param>
/// <param name="ReportingClass">The reporting class.</param>
/// <param name="OutgoingMappings">The mappings from this account; omitted when they were not loaded.</param>
/// <param name="IncomingMappings">The mappings to this account; omitted when they were not loaded.</param>
/// <param name="CreatedAt">The creation time.</param>
public sealed record LedgerAccountDto(
    Guid Id,
    Guid? TenantId,
    Guid? CompanyId,
    string AccountCode,
    string Name,
    string AccountName,
    string? Description,
    string AccountClass,
    string AccountType,
    string NormalBalance,
    Guid? ParentAccountId,
    int Level,
    string HierarchyPath,
    string Currency,
    Guid? VatCodeId,
    string? VatCode,
    Guid? DefaultCostCenterId,
    string? DefaultCostCenterCode,
    bool OpenItemsEnabled,
    IReadOnlyList<string> AllowedCurrencies,
    bool IsPostable,
    bool IsReconciliationAccount,
    string? ReconciliationType,
    bool AllowsManualPosting,
    bool IsCostCenterMandatory,
    bool IsSystem,
    bool IsActive,
    string? TemplateCode,
    string? StatutoryCode,
    string? ReportingClass,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<LedgerAccountMappingDto>? OutgoingMappings,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<LedgerAccountMappingDto>? IncomingMappings,
    DateTime? CreatedAt);

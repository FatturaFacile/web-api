// <copyright file="GrIrAccountSet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// The accounts of the GR/IR closing of a company.
/// </summary>
/// <param name="AccountingStandard">The accounting standard (swiss_or or oic).</param>
/// <param name="ClearingAccountCode">The clearing account code.</param>
/// <param name="ClearingAccountName">The clearing account name.</param>
/// <param name="AccruedAccountCode">The accrued liability account code.</param>
/// <param name="AccruedAccountName">The accrued liability account name.</param>
/// <param name="Source">Where the accounts come from: tenant, default or config.</param>
public sealed record GrIrAccountSet(
    string AccountingStandard,
    string ClearingAccountCode,
    string ClearingAccountName,
    string AccruedAccountCode,
    string AccruedAccountName,
    string Source)
{
    /// <summary>
    /// The accounts come from a mapping of the company.
    /// </summary>
    public const string SourceTenant = "tenant";

    /// <summary>
    /// The accounts come from the default mapping of the standard.
    /// </summary>
    public const string SourceDefault = "default";

    /// <summary>
    /// The accounts come from the built-in defaults.
    /// </summary>
    public const string SourceConfig = "config";
}

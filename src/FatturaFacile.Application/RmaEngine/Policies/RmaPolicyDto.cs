// <copyright file="RmaPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Policies;

/// <summary>
/// A return policy of a legal entity (Laravel "RmaPolicyResource").
/// </summary>
/// <param name="Id">The policy.</param>
/// <param name="LegalEntityId">The legal entity; none for the policy of the whole company.</param>
/// <param name="FiscalCountry">The fiscal regime ("IT" or "CH").</param>
/// <param name="ReturnWindowDays">The return window, in days.</param>
/// <param name="WarrantyMonths">The warranty, in months.</param>
/// <param name="RestockingFeePercent">The restocking fee of a commercial return, in percent.</param>
/// <param name="DefaultCarrierCode">The default carrier.</param>
/// <param name="RequireLotMatch">Whether a lot or serial number must exist in the stock records.</param>
/// <param name="IsActive">Whether the policy applies.</param>
public sealed record RmaPolicyDto(
    Guid Id,
    Guid? LegalEntityId,
    string FiscalCountry,
    int ReturnWindowDays,
    int WarrantyMonths,
    decimal RestockingFeePercent,
    string? DefaultCarrierCode,
    bool RequireLotMatch,
    bool IsActive)
{
    /// <summary>
    /// Builds the view of a policy.
    /// </summary>
    /// <param name="policy">The policy.</param>
    /// <returns>The view.</returns>
    public static RmaPolicyDto From(RmaPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return new RmaPolicyDto(
            policy.Id,
            policy.LegalEntityId,
            policy.FiscalCountry,
            policy.ReturnWindowDays,
            policy.WarrantyMonths,
            policy.RestockingFeePercent,
            policy.DefaultCarrierCode,
            policy.RequireLotMatch,
            policy.IsActive);
    }
}

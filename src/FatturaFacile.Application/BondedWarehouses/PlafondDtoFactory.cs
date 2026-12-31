// <copyright file="PlafondDtoFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Builds the guarantee view of an authorization.
/// </summary>
public static class PlafondDtoFactory
{
    /// <summary>Builds the view.</summary>
    /// <param name="authorization">The authorization.</param>
    /// <returns>The view.</returns>
    public static PlafondDto From(CustomsWarehouseAuthorization authorization)
    {
        ArgumentNullException.ThrowIfNull(authorization);
        return new PlafondDto(
            authorization.Id,
            authorization.AuthorizationCode,
            authorization.RegimeType,
            authorization.Currency,
            authorization.CguGuaranteeReference,
            authorization.CguMaxCeilingAmount,
            authorization.CguUtilizedAmount,
            authorization.AvailablePlafond,
            authorization.UtilizationPercent,
            authorization.IsActive);
    }
}

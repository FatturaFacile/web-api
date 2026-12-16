// <copyright file="DriverRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FluentValidation.Results;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>The rules of an allocation driver form (Laravel "DriverRequest") and the copy of its fields to a driver.</summary>
public static class DriverRules
{
    private const int MaxCode = 40;
    private const int MaxName = 160;
    private const int MaxUnit = 24;

    /// <summary>Checks the fields that need no database.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, DriverFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "code", body.Code, Presence.Required, MaxCode);
        ContractRules.Text(failures, "name", body.Name, Presence.Required, MaxName);
        ContractRules.OneOf(failures, "driver_type", body.DriverType, Presence.Required, AnalyticalContract.DriverTypes);
        ContractRules.Text(failures, "unit", body.Unit, Presence.Optional, MaxUnit);
    }

    /// <summary>Checks that the code is not taken by another driver.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="exceptId">The driver being changed.</param>
    /// <param name="lookups">The database checks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public static Task CheckLookupsAsync(ICollection<ValidationFailure> failures, DriverFields body, Guid? exceptId, DriverLookups lookups, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(lookups);
        return CheckCodeAsync(failures, body, exceptId, lookups, cancellationToken);
    }

    /// <summary>Copies the fields that were sent to a driver; the code and the type of a system driver stay as they are.</summary>
    /// <param name="driver">The driver.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(AllocationDriver driver, DriverFields body)
    {
        ArgumentNullException.ThrowIfNull(driver);
        ArgumentNullException.ThrowIfNull(body);
        if (!driver.IsSystem)
        {
            driver.Code = body.Code.Value!;
            driver.DriverType = body.DriverType.Value!;
        }

        driver.Name = body.Name.Value!;
        if (body.Unit.HasValue)
        {
            driver.Unit = body.Unit.Value;
        }

        driver.IsActive = body.IsActive.Value ?? driver.IsActive;
    }

    private static async Task CheckCodeAsync(ICollection<ValidationFailure> failures, DriverFields body, Guid? exceptId, DriverLookups lookups, CancellationToken cancellationToken)
    {
        if (body.Code.Value is { Length: > 0 and <= MaxCode } code && await lookups.CodeTakenAsync(code, exceptId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }
    }
}

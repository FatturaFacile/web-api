// <copyright file="AllocationDriverRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.IndustrialCosting.Drivers;

/// <summary>The rules of the allocation drivers.</summary>
public static class AllocationDriverRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="creating">Whether the driver is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, AllocationDriverFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(fields);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", fields.Code, required, 40);
        ContractRules.Text(failures, "name", fields.Name, required, 160);
        ContractRules.Text(failures, "unit_of_measure", fields.UnitOfMeasure, required, 40);
        ContractRules.OneOf(failures, "source_module", fields.SourceModule, Presence.Optional, DriverSources.All);
        ContractRules.OneOf(failures, "driver_type", fields.DriverType, Presence.Optional, DriverTypes.All);
    }

    /// <summary>Copies the sent fields onto a driver.</summary>
    /// <param name="driver">The driver.</param>
    /// <param name="fields">The fields.</param>
    public static void Apply(CostAllocationDriver driver, AllocationDriverFields fields)
    {
        ArgumentNullException.ThrowIfNull(driver);
        ArgumentNullException.ThrowIfNull(fields);
        driver.Code = fields.Code.Or(driver.Code)!;
        driver.Name = fields.Name.Or(driver.Name)!;
        driver.UnitOfMeasure = fields.UnitOfMeasure.Or(driver.UnitOfMeasure)!;
        driver.SourceModule = fields.SourceModule.Value ?? driver.SourceModule;
        driver.DriverType = fields.DriverType.Value ?? driver.DriverType;
    }

    /// <summary>Checks that no other own driver has the code.</summary>
    /// <param name="drivers">The drivers.</param>
    /// <param name="driver">The driver.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public static Task EnsureCodeIsFreeAsync(IRepository<CostAllocationDriver> drivers, CostAllocationDriver driver, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(drivers);
        ArgumentNullException.ThrowIfNull(driver);
        return CheckCodeAsync(drivers, driver, cancellationToken);
    }

    private static async Task CheckCodeAsync(IRepository<CostAllocationDriver> drivers, CostAllocationDriver driver, CancellationToken cancellationToken)
    {
        var id = driver.Id;
        var code = driver.Code;
        if (await drivers.AnyAsync(d => d.Code == code && d.Id != id && d.TenantId != null, cancellationToken).ConfigureAwait(false))
        {
            throw IndustrialCostingErrors.DriverCodeTaken();
        }
    }
}

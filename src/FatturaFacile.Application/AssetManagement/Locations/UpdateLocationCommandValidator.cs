// <copyright file="UpdateLocationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Locations;

/// <summary>Validates <see cref="UpdateLocationCommand"/>.</summary>
public sealed class UpdateLocationCommandValidator : AbstractValidator<UpdateLocationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateLocationCommandValidator"/> class.</summary>
    /// <param name="locations">The locations.</param>
    /// <param name="warehouses">The warehouses.</param>
    public UpdateLocationCommandValidator(IRepository<AssetLocation> locations, IRepository<Warehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(locations);
        ArgumentNullException.ThrowIfNull(warehouses);
        this.Check((command, failures) => LocationRules.Check(failures, command, Presence.RequiredWhenSent));
        this.CheckLookups((command, failures, cancellationToken) => LocationRules.CheckLookupsAsync(failures, command, command.Id, locations, warehouses, cancellationToken));
    }
}

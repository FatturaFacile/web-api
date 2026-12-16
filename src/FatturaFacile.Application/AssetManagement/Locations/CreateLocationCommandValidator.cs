// <copyright file="CreateLocationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Locations;

/// <summary>Validates <see cref="CreateLocationCommand"/>.</summary>
public sealed class CreateLocationCommandValidator : AbstractValidator<CreateLocationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateLocationCommandValidator"/> class.</summary>
    /// <param name="locations">The locations.</param>
    /// <param name="warehouses">The warehouses.</param>
    public CreateLocationCommandValidator(IRepository<AssetLocation> locations, IRepository<Warehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(locations);
        ArgumentNullException.ThrowIfNull(warehouses);
        this.Check((command, failures) => LocationRules.Check(failures, command, Presence.Required));
        this.CheckLookups((command, failures, cancellationToken) => LocationRules.CheckLookupsAsync(failures, command, Guid.Empty, locations, warehouses, cancellationToken));
    }
}

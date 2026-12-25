// <copyright file="SaveCustomsTariffGridCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Creates a tariff grid, or changes the fields sent.</summary>
public sealed record SaveCustomsTariffGridCommand : ICommand<CustomsTariffGridDto>, ITransactionalRequest
{
    /// <summary>Gets the grid to change; <see langword="null"/> to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the type of service.</summary>
    public Optional<string?> ServiceType { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>Gets a value indicating whether the grid is in use.</summary>
    public Optional<bool?> IsActive { get; init; }
}

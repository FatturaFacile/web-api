// <copyright file="CreateClassCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Classes;

/// <summary>Creates an operational asset class (Laravel "StoreAssetClassRequest").</summary>
public sealed record CreateClassCommand : ICommand<AssetClassDto>, ITransactionalRequest
{
    /// <summary>Gets the code (up to 60 characters, unique per company).</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name (up to 150 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the criticality: low, medium, high or mission_critical.</summary>
    public Optional<string?> Criticality { get; init; }

    /// <summary>Gets the default interval between two maintenance operations, in days (1 to 3650).</summary>
    public Optional<int?> DefaultMaintenanceIntervalDays { get; init; }

    /// <summary>Gets a value indicating whether the assets of the class need a custodian.</summary>
    public Optional<bool?> RequiresCustodian { get; init; }

    /// <summary>Gets a value indicating whether the assets of the class need calibration.</summary>
    public Optional<bool?> RequiresCalibration { get; init; }
}

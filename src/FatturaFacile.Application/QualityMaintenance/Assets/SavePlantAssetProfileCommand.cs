// <copyright file="SavePlantAssetProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Creates or changes the plant profile of an asset.</summary>
public sealed record SavePlantAssetProfileCommand : ICommand<PlantAssetDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the criticality.</summary>
    public Optional<string?> Criticality { get; init; }

    /// <summary>Gets the operational status.</summary>
    public Optional<string?> OperationalStatus { get; init; }

    /// <summary>Gets the node type.</summary>
    public Optional<string?> NodeType { get; init; }

    /// <summary>Gets the manufacturer.</summary>
    public Optional<string?> Manufacturer { get; init; }

    /// <summary>Gets the model.</summary>
    public Optional<string?> Model { get; init; }

    /// <summary>Gets the running hours.</summary>
    public Optional<decimal?> OperatingHours { get; init; }

    /// <summary>Gets the cycle count.</summary>
    public Optional<int?> CycleCount { get; init; }

    /// <summary>Gets the meter code of the running hours.</summary>
    public Optional<string?> HoursMeterCode { get; init; }

    /// <summary>Gets the spare parts.</summary>
    public Optional<IReadOnlyList<PlantSparePart>?> SpareParts { get; init; }

    /// <summary>Gets the technical specifications.</summary>
    public Optional<IReadOnlyDictionary<string, JsonElement>?> TechnicalSpecs { get; init; }
}

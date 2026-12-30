// <copyright file="SaveCustomsDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Opens a dossier or changes one; a field that is not sent keeps its value.</summary>
public sealed record SaveCustomsDossierCommand : ICommand<CustomsDossierDto>, ITransactionalRequest
{
    /// <summary>Gets the dossier to change; <see langword="null"/> to open one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the customer contact.</summary>
    public Optional<Guid?> CustomerContactId { get; init; }

    /// <summary>Gets the type of service.</summary>
    public Optional<string?> ServiceType { get; init; }

    /// <summary>Gets the direction.</summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the status; not accepted when a dossier is opened.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the country of origin.</summary>
    public Optional<string?> OriginCountry { get; init; }

    /// <summary>Gets the country of destination.</summary>
    public Optional<string?> DestinationCountry { get; init; }

    /// <summary>Gets the Incoterms code.</summary>
    public Optional<string?> Incoterms { get; init; }

    /// <summary>Gets the gross weight in kilograms.</summary>
    public Optional<decimal?> GrossWeightKg { get; init; }

    /// <summary>Gets the volume in cubic metres.</summary>
    public Optional<decimal?> VolumeM3 { get; init; }

    /// <summary>Gets the number of packages.</summary>
    public Optional<int?> Packages { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}

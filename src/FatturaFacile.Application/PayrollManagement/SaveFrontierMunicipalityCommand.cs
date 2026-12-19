// <copyright file="SaveFrontierMunicipalityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Adds or updates a municipality of the company in the border zone list; the shared rows are never changed.</summary>
public sealed record SaveFrontierMunicipalityCommand : ICommand<FrontierMunicipalityDto>, ITransactionalRequest
{
    /// <summary>Gets the ISTAT code (six digits).</summary>
    public string? IstatCode { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the province (two letters).</summary>
    public Optional<string?> Province { get; init; }

    /// <summary>Gets the distance from the border in kilometres, from 0 to 999.</summary>
    public Optional<decimal?> DistanceKm { get; init; }

    /// <summary>Gets a value indicating whether the municipality is in the border zone; true when it is missing.</summary>
    public Optional<bool?> InBorderZone { get; init; }
}

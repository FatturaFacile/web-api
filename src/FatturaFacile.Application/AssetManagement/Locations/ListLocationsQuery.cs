// <copyright file="ListLocationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Locations;

/// <summary>Lists the asset locations by code (at most 1000).</summary>
public sealed record ListLocationsQuery : IQuery<IReadOnlyList<AssetLocationDto>>;

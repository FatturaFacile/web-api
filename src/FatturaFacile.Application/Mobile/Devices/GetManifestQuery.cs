// <copyright file="GetManifestQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Gets what the current device reports to hold offline; a request that does not come from a registered device gets an empty
/// manifest (Laravel "MobileDeviceController@manifest").
/// </summary>
public sealed record GetManifestQuery : IQuery<IReadOnlyList<ManifestEntryDto>>;

// <copyright file="UpdateManifestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// The app reports what it holds offline so that the server can plan the incremental syncs (Laravel
/// "MobileDeviceController@updateManifest").
/// </summary>
/// <param name="Entities">The entities held offline.</param>
public sealed record UpdateManifestCommand(IReadOnlyList<ManifestEntryInput>? Entities) : ICommand<IReadOnlyList<ManifestEntryDto>>, ITransactionalRequest;

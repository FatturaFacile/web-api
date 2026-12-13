// <copyright file="DispatchManifestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Dispatches every shipment of a manifest that has not left yet.
/// </summary>
/// <param name="ManifestId">The manifest.</param>
public sealed record DispatchManifestCommand(Guid ManifestId) : ICommand<ManifestDto>, ITransactionalRequest;

// <copyright file="GetManifestQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Reads one manifest with its shipments.
/// </summary>
/// <param name="ManifestId">The manifest.</param>
public sealed record GetManifestQuery(Guid ManifestId) : IQuery<ManifestDto>;

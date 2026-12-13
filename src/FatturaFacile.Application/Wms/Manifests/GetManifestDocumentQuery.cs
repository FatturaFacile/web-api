// <copyright file="GetManifestDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Renders the printable manifest (bordero).
/// </summary>
/// <param name="ManifestId">The manifest.</param>
/// <param name="Format">"html" for the HTML text; PDF otherwise.</param>
public sealed record GetManifestDocumentQuery(Guid ManifestId, string? Format) : IQuery<ManifestDocumentFile>;

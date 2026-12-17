// <copyright file="GetViewerManifestQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Viewer;

/// <summary>Reads the viewer manifest of a revision.</summary>
/// <param name="Id">The revision.</param>
public sealed record GetViewerManifestQuery(Guid Id) : IQuery<ViewerManifestDto>;

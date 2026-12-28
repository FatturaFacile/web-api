// <copyright file="ExternalEventRef.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>An event written to a calendar.</summary>
/// <param name="Id">The identifier at the provider.</param>
/// <param name="Etag">The version tag.</param>
public sealed record ExternalEventRef(string Id, string? Etag);

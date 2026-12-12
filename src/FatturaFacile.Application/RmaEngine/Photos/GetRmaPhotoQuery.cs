// <copyright file="GetRmaPhotoQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Photos;

/// <summary>
/// Reads a stored photo by its path ("GET /api/v1/rma-engine/photos?path=...").
/// </summary>
/// <param name="Path">The storage path.</param>
public sealed record GetRmaPhotoQuery(string? Path) : IQuery<RmaPhotoFile>;

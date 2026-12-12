// <copyright file="StoreRmaPhotosCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Photos;

/// <summary>
/// Uploads evidence photos ("POST /api/v1/rma-engine/photos"); the returned metadata goes on the return lines or the inspection.
/// </summary>
public sealed record StoreRmaPhotosCommand : ICommand<IReadOnlyList<RmaStoredPhotoDto>>
{
    /// <summary>Gets the uploaded photos.</summary>
    public IReadOnlyList<RmaPhotoUpload> Photos { get; init; } = [];

    /// <summary>Gets who took the photos ("customer" by default, or "warehouse").</summary>
    public Optional<string?> Kind { get; init; }
}

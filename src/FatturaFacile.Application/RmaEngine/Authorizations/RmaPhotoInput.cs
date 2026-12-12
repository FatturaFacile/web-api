// <copyright file="RmaPhotoInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RmaEngine.Eligibility;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// A photo of a line of the body of a return request: the stored path, its name and who took it.
/// </summary>
public sealed record RmaPhotoInput
{
    /// <summary>Gets the stored path of the photo.</summary>
    public Optional<string?> Path { get; init; }

    /// <summary>Gets the name of the photo.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets who took the photo: "customer" or "warehouse".</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>
    /// Builds the photo to store.
    /// </summary>
    /// <returns>The photo.</returns>
    public RmaPhoto ToPhoto() => new(Path.Value ?? string.Empty, Name.Value, Kind.Value);
}

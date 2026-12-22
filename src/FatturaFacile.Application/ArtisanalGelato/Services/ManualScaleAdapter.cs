// <copyright file="ManualScaleAdapter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Default <see cref="IScalePort"/> adapter when no hardware scale is connected.
/// </summary>
public sealed class ManualScaleAdapter : IScalePort
{
    /// <inheritdoc/>
    public string Source => "manual";

    /// <inheritdoc/>
    public decimal? Read(string? device) => null;
}

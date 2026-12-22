// <copyright file="IScalePort.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Port for reading a weight in grams from a connected laboratory scale.
/// </summary>
public interface IScalePort
{
    /// <summary>Gets the source identifier stored on recorded readings.</summary>
    public string Source { get; }

    /// <summary>Reads a stable weight in grams from the specified device, or <see langword="null"/> when unavailable.</summary>
    /// <param name="device">Optional device identifier.</param>
    /// <returns>The measured grams, or <see langword="null"/> if no stable reading is available.</returns>
    public decimal? Read(string? device);
}

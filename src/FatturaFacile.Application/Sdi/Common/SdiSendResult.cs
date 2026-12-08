// <copyright file="SdiSendResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Common;

/// <summary>
/// The answer of an SDI channel.
/// </summary>
/// <param name="Provider">The channel.</param>
/// <param name="Identifier">The identifier of the transmission, <see langword="null"/> when refused.</param>
/// <param name="Error">Why the channel refused the file, <see langword="null"/> when accepted.</param>
public sealed record SdiSendResult(string Provider, string? Identifier, string? Error)
{
    /// <summary>
    /// Gets a value indicating whether the channel accepted the file.
    /// </summary>
    public bool Accepted => Identifier is not null;
}

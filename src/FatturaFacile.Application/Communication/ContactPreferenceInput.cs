// <copyright file="ContactPreferenceInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>Opts a contact out of, or back into, one channel.</summary>
public sealed class ContactPreferenceInput
{
    /// <summary>Gets the channel.</summary>
    public string? Channel { get; init; }

    /// <summary>Gets a value indicating whether the contact opts out.</summary>
    public bool? IsOptedOut { get; init; }

    /// <summary>Gets why.</summary>
    public string? Reason { get; init; }
}

// <copyright file="InboundMessageRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>The shapes of a received message.</summary>
public static class InboundMessageRules
{
    /// <summary>The longest address.</summary>
    public const int MaxAddressLength = 190;

    /// <summary>The longest name.</summary>
    public const int MaxNameLength = 160;

    /// <summary>The longest subject.</summary>
    public const int MaxSubjectLength = 255;

    /// <summary>The longest text.</summary>
    public const int MaxBodyLength = 20_000;

    /// <summary>Tells whether a text is present and not too long.</summary>
    /// <param name="value">The text.</param>
    /// <param name="maxLength">The longest length.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsText(string? value, int maxLength) => !string.IsNullOrWhiteSpace(value) && value.Length <= maxLength;
}

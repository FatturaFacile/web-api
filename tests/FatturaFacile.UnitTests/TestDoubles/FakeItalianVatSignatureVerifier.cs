// <copyright file="FakeItalianVatSignatureVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat.Lipe;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A signature verifier with a scripted answer.
/// </summary>
public sealed class FakeItalianVatSignatureVerifier : IItalianVatSignatureVerifier
{
    /// <summary>Gets or sets a value indicating whether the next signature verifies.</summary>
    public bool Accepts { get; set; } = true;

    /// <summary>Gets the content of the last verification, as UTF-8 text.</summary>
    public string? Content { get; private set; }

    /// <inheritdoc />
    public bool Verify(ReadOnlySpan<byte> content, string signature, string certificate, DateTime now)
    {
        Content = System.Text.Encoding.UTF8.GetString(content);
        return Accepts;
    }

    /// <inheritdoc />
    public string? Fingerprint(string certificate) => "print-of-" + certificate;
}

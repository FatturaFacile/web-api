// <copyright file="BarcodeGenerationException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// A value cannot be encoded or rendered as a barcode. <see cref="Reason"/> is one of the <see cref="BarcodeFailure"/> codes.
/// </summary>
[SuppressMessage("Roslynator", "RCS1194:Implement exception constructors", Justification = "The exception always carries a failure reason.")]
[SuppressMessage("Design", "CA1032:Implement standard exception constructors", Justification = "The exception always carries a failure reason.")]
public sealed class BarcodeGenerationException : Exception
{
    private BarcodeGenerationException(string reason, string? value)
        : base("The barcode cannot be generated: " + reason)
    {
        Reason = reason;
        Value = value;
    }

    /// <summary>
    /// Gets the failure reason, one of the <see cref="BarcodeFailure"/> codes.
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// Gets the value that could not be encoded, when known.
    /// </summary>
    public string? Value { get; }

    /// <summary>
    /// Creates the exception for a reason.
    /// </summary>
    /// <param name="reason">The reason, one of the <see cref="BarcodeFailure"/> codes.</param>
    /// <param name="value">The value that could not be encoded.</param>
    /// <returns>The exception.</returns>
    public static BarcodeGenerationException Because(string reason, string? value = null) => new(reason, value);
}

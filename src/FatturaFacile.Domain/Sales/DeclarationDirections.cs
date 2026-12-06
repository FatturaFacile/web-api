// <copyright file="DeclarationDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The directions of a declaration of intent (the Italian "lettera d'intento").
/// </summary>
public static class DeclarationDirections
{
    /// <summary>
    /// The declaration was received from a customer: the company may invoice that customer without VAT up to the ceiling.
    /// </summary>
    public const string Received = "received";

    /// <summary>
    /// The declaration was issued by the company to a supplier.
    /// </summary>
    public const string Issued = "issued";

    /// <summary>
    /// Returns whether a direction is known.
    /// </summary>
    /// <param name="direction">The direction.</param>
    /// <returns><see langword="true"/> when the direction is "received" or "issued".</returns>
    public static bool IsValid(string? direction) =>
        string.Equals(direction, Received, StringComparison.Ordinal) || string.Equals(direction, Issued, StringComparison.Ordinal);
}

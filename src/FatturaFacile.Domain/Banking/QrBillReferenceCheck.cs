// <copyright file="QrBillReferenceCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Banking;

/// <summary>
/// The outcome of checking a creditor account against a payment reference.
/// </summary>
/// <param name="Type">The reference type the reference looks like (see <see cref="QrBillReferenceTypes"/>).</param>
/// <param name="Normalized">The reference without spaces in upper case, or <see langword="null"/> when there is none.</param>
/// <param name="Errors">The rule violations found; empty when the pair is valid.</param>
public sealed record QrBillReferenceCheck(string Type, string? Normalized, IReadOnlyList<string> Errors)
{
    /// <summary>
    /// Gets a value indicating whether the account and the reference belong together.
    /// </summary>
    public bool IsValid => Errors.Count == 0;
}

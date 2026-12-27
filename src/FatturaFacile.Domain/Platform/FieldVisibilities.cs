// <copyright file="FieldVisibilities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// How a role sees a sensitive field.
/// </summary>
public static class FieldVisibilities
{
    /// <summary>The value is shown.</summary>
    public const string Visible = "visible";

    /// <summary>The value is partially shown.</summary>
    public const string Masked = "masked";

    /// <summary>The value is not returned.</summary>
    public const string Hidden = "hidden";

    /// <summary>The kind of a money field, the default.</summary>
    public const string AmountKind = "amount";

    /// <summary>The kind of a bank account field.</summary>
    public const string IbanKind = "iban";

    /// <summary>Gets the visibilities.</summary>
    public static IReadOnlyList<string> All { get; } = [Visible, Masked, Hidden];

    /// <summary>Gets the field kinds.</summary>
    public static IReadOnlyList<string> Kinds { get; } = [AmountKind, IbanKind];
}

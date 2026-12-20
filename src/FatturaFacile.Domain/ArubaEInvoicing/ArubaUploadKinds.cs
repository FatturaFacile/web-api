// <copyright file="ArubaUploadKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The kinds of invoice file that can be handed to Aruba.</summary>
public static class ArubaUploadKinds
{
    /// <summary>The file is already signed (CAdES, ".p7m").</summary>
    public const string SignedFile = "signed";

    /// <summary>The file is plain XML; Aruba signs it when the configuration asks for it.</summary>
    public const string PlainFile = "unsigned";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [SignedFile, PlainFile];
}

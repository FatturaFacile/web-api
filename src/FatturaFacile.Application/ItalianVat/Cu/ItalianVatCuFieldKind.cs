// <copyright file="ItalianVatCuFieldKind.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// How a field of the telematic file is written.
/// </summary>
public enum ItalianVatCuFieldKind
{
    /// <summary>Right-justified and zero-padded.</summary>
    Numeric = 0,

    /// <summary>Upper case ASCII, left-justified and space-padded.</summary>
    Alpha = 1,

    /// <summary>A date written ddmmyyyy, spaces when empty.</summary>
    Date = 2,
}

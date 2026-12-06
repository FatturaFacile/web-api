// <copyright file="PreferenceKind.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.Preferences;

/// <summary>
/// The shape of a preference option.
/// </summary>
public enum PreferenceKind
{
    /// <summary>
    /// A string.
    /// </summary>
    Text = 0,

    /// <summary>
    /// A whole number.
    /// </summary>
    WholeNumber = 1,

    /// <summary>
    /// A decimal number.
    /// </summary>
    Number = 2,

    /// <summary>
    /// A boolean (true, false, 1, 0, "1" or "0").
    /// </summary>
    Boolean = 3,

    /// <summary>
    /// An object with a fixed set of options.
    /// </summary>
    Section = 4,

    /// <summary>
    /// A list of objects or values of the same shape.
    /// </summary>
    List = 5,

    /// <summary>
    /// An object with free keys and values of the same shape.
    /// </summary>
    Map = 6,
}

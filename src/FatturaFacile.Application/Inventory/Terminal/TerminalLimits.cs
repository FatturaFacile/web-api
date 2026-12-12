// <copyright file="TerminalLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// The size limits of the fields a handheld terminal sends.
/// </summary>
public static class TerminalLimits
{
    /// <summary>
    /// The maximum length of a scanned item code.
    /// </summary>
    public const int ItemCodeMaxLength = 500;

    /// <summary>
    /// The maximum length of a scanned bin code.
    /// </summary>
    public const int BinCodeMaxLength = 100;

    /// <summary>
    /// The maximum length of a lot number.
    /// </summary>
    public const int LotNumberMaxLength = 100;

    /// <summary>
    /// The maximum length of a serial number.
    /// </summary>
    public const int SerialNumberMaxLength = 100;
}

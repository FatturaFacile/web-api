// <copyright file="ClmNoticeMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The ways a termination notice is sent.
/// </summary>
public static class ClmNoticeMethods
{
    /// <summary>The value "PEC".</summary>
    public const string Pec = "PEC";

    /// <summary>The value "RegisteredMail".</summary>
    public const string RegisteredMail = "RegisteredMail";

    /// <summary>The value "Email".</summary>
    public const string Email = "Email";

    /// <summary>The value "Portal".</summary>
    public const string Portal = "Portal";

    /// <summary>The value "Courier".</summary>
    public const string Courier = "Courier";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Pec, RegisteredMail, Email, Portal, Courier];
}

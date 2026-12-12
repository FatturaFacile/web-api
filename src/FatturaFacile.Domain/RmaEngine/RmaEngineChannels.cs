// <copyright file="RmaEngineChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// Where an RMA request came from (Laravel enum "ReturnChannel"): the customer portal, the web shop, the point of sale or the B2B back office.
/// </summary>
public static class RmaEngineChannels
{
    /// <summary>The customer portal.</summary>
    public const string Portal = "portal";

    /// <summary>The web shop.</summary>
    public const string Ecommerce = "ecommerce";

    /// <summary>The point of sale.</summary>
    public const string Pos = "pos";

    /// <summary>A B2B call to customer service.</summary>
    public const string B2BCall = "b2b_call";

    /// <summary>Gets every channel.</summary>
    public static IReadOnlyList<string> All { get; } = [Portal, Ecommerce, Pos, B2BCall];
}

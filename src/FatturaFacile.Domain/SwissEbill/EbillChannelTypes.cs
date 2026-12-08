// <copyright file="EbillChannelTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// The kinds of eBill recipient.
/// </summary>
public static class EbillChannelTypes
{
    /// <summary>A business.</summary>
    public const string B2bEnterprise = "b2b_enterprise";

    /// <summary>A private person.</summary>
    public const string B2cPrivate = "b2c_private";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [B2bEnterprise, B2cPrivate];
}

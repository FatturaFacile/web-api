// <copyright file="EbillTransmissionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// The states of an eBill transmission known so far; the lifecycle is part of slice B6d.
/// </summary>
public static class EbillTransmissionStatuses
{
    /// <summary>Not handed to the network yet.</summary>
    public const string Draft = "draft";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft];
}

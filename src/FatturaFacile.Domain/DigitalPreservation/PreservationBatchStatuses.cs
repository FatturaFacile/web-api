// <copyright file="PreservationBatchStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DigitalPreservation;

/// <summary>The states of a preservation batch.</summary>
public static class PreservationBatchStatuses
{
    /// <summary>The batch is being collected and can still be sealed.</summary>
    public const string Draft = "draft";

    /// <summary>The batch is sealed: hashed, chained and time stamped.</summary>
    public const string Sealed = "sealed";

    /// <summary>The batch was handed to the external conservator.</summary>
    public const string Dispatched = "dispatched";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Sealed, Dispatched];
}

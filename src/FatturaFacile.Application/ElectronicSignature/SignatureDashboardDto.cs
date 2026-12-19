// <copyright file="SignatureDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The cards of the signature center.</summary>
public sealed class SignatureDashboardDto
{
    /// <summary>Gets the envelopes out for signature.</summary>
    public int Pending { get; init; }

    /// <summary>Gets the envelopes completed this month.</summary>
    public int CompletedThisMonth { get; init; }

    /// <summary>Gets the open envelopes that expire within three days.</summary>
    public int ExpiringSoon { get; init; }

    /// <summary>Gets the envelopes declined or expired in the last 30 days.</summary>
    public int DeclinedOrFailed { get; init; }
}

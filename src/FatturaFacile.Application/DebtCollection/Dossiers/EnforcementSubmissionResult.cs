// <copyright file="EnforcementSubmissionResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>What the enforcement channel answered to a submission.</summary>
public sealed record EnforcementSubmissionResult
{
    /// <summary>Gets a value indicating whether the office took the request.</summary>
    public bool Accepted { get; init; }

    /// <summary>Gets the reference the channel gave to the request (the protocol number of the office), if any.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets why the request was refused.</summary>
    public string? Error { get; init; }

    /// <summary>Creates the answer of a request that was taken.</summary>
    /// <param name="reference">The reference of the channel.</param>
    /// <returns>The result.</returns>
    public static EnforcementSubmissionResult Accept(string? reference) => new() { Accepted = true, Reference = reference };

    /// <summary>Creates the answer of a request that was refused.</summary>
    /// <param name="error">Why.</param>
    /// <returns>The result.</returns>
    public static EnforcementSubmissionResult Refuse(string error) => new() { Accepted = false, Error = error };
}

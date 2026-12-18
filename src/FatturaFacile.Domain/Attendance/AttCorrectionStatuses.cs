// <copyright file="AttCorrectionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>The states of a correction request.</summary>
public static class AttCorrectionStatuses
{
    /// <summary>The request waits for the personnel office.</summary>
    public const string Pending = "pending";

    /// <summary>The request was approved and the punch written.</summary>
    public const string Approved = "approved";

    /// <summary>The request was rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>Gets the states.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Approved, Rejected];
}

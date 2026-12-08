// <copyright file="SandboxTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.SwissEbill;

/// <summary>
/// A submission the simulator remembers while the process lives.
/// </summary>
/// <param name="Id">The transaction identifier.</param>
/// <param name="SubmittedAt">When it was submitted.</param>
/// <param name="Recipient">The participant id of the recipient.</param>
public sealed record SandboxTransaction(string Id, DateTime SubmittedAt, string Recipient)
{
    /// <summary>Gets when it was recalled.</summary>
    public DateTime? RecalledAt { get; init; }
}

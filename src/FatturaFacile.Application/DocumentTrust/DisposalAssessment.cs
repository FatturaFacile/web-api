// <copyright file="DisposalAssessment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Whether a closed package can be disposed of.</summary>
/// <param name="Package">The package.</param>
/// <param name="ExpiryDate">The day the retention ends.</param>
/// <param name="BlockedReason">Why the package cannot be disposed of yet, one of <see cref="DisposalBlocks"/>; empty when it can.</param>
public sealed record DisposalAssessment(PreservationPackage Package, DateOnly ExpiryDate, string? BlockedReason)
{
    /// <summary>Gets a value indicating whether a disposal can be proposed or executed now.</summary>
    public bool Eligible => BlockedReason is null;
}

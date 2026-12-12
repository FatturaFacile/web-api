// <copyright file="RmaApprovalLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// A line of the body of an approval: the line of the return and the quantity customer service approves.
/// </summary>
public sealed record RmaApprovalLineInput
{
    /// <summary>Gets the line of the return.</summary>
    public Optional<Guid?> LineId { get; init; }

    /// <summary>Gets the approved quantity, from zero to the requested one.</summary>
    public Optional<decimal?> ApprovedQty { get; init; }
}

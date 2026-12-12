// <copyright file="RmaAuthorizationLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RmaEngine.Eligibility;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// A line of the body of a return request: the line of the source document and the quantity to return.
/// </summary>
public sealed record RmaAuthorizationLineInput
{
    /// <summary>Gets the line of the source document.</summary>
    public Optional<Guid?> SourceLineId { get; init; }

    /// <summary>Gets the quantity to return.</summary>
    public Optional<decimal?> RequestedQty { get; init; }

    /// <summary>Gets why the line comes back.</summary>
    public Optional<string?> ReturnReasonCode { get; init; }

    /// <summary>Gets the lot number.</summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>Gets the serial number.</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the photos of the line.</summary>
    public Optional<IReadOnlyList<RmaPhotoInput>?> PhotoAttachments { get; init; }

    /// <summary>
    /// Builds the line the eligibility rules check.
    /// </summary>
    /// <returns>The requested line.</returns>
    public RmaRequestedLine ToRequested() =>
        new(
            SourceLineId.Value!.Value,
            RequestedQty.Value ?? 0m,
            ReturnReasonCode.Value!,
            LotNumber.Value,
            SerialNumber.Value,
            [.. (PhotoAttachments.Value ?? []).Select(p => p.ToPhoto())]);
}

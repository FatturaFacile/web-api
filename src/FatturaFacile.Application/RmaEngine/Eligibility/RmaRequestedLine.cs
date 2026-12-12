// <copyright file="RmaRequestedLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// A line the customer asks to return, before the eligibility rules check it.
/// </summary>
/// <param name="SourceLineId">The line of the source document.</param>
/// <param name="RequestedQty">The quantity to return.</param>
/// <param name="ReasonCode">The reason the line comes back.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="Photos">The photos of the line.</param>
public sealed record RmaRequestedLine(
    Guid SourceLineId,
    decimal RequestedQty,
    string ReasonCode,
    string? LotNumber,
    string? SerialNumber,
    IReadOnlyList<RmaPhoto> Photos);

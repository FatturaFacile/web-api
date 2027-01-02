// <copyright file="SelfBillingAcceptanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The evidence of the acceptance of the supplier.</summary>
/// <param name="IsAccepted">The is accepted.</param>
/// <param name="Source">The source.</param>
/// <param name="SignedOn">The signed on.</param>
/// <param name="Reference">The reference.</param>
/// <param name="HasDocument">The has document.</param>
/// <param name="AcceptedAt">The accepted at.</param>
/// <param name="AcceptedIp">The accepted ip.</param>
/// <param name="AcceptedBy">The accepted by.</param>
public sealed record SelfBillingAcceptanceDto(bool IsAccepted, string? Source, DateOnly? SignedOn, string? Reference, bool HasDocument, DateTime? AcceptedAt, string? AcceptedIp, string? AcceptedBy);

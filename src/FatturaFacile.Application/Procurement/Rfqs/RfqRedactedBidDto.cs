// <copyright file="RfqRedactedBidDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A supplier bid while the bidding is sealed: no price is disclosed (Laravel "SupplierBidResource", redacted shape).
/// </summary>
/// <param name="Id">The bid identifier.</param>
/// <param name="RfqId">The RFQ.</param>
/// <param name="InvitationId">The invitation.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="Status">The status.</param>
/// <param name="SubmittedAt">When the bid was submitted.</param>
/// <param name="IsRedacted">Always true for this shape.</param>
public sealed record RfqRedactedBidDto(Guid Id, Guid RfqId, Guid InvitationId, Guid SupplierId, string? SupplierName, string Status, DateTime? SubmittedAt, bool IsRedacted);

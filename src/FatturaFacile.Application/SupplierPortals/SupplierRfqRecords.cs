// <copyright file="SupplierRfqRecords.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The request for quotation records the portal reads.</summary>
/// <param name="Rfqs">The requests.</param>
/// <param name="Lines">The lines.</param>
/// <param name="Invitations">The invitations.</param>
/// <param name="Bids">The bids.</param>
/// <param name="BidLines">The bid lines.</param>
/// <param name="Attachments">The tender documents.</param>
public sealed record SupplierRfqRecords(
    IRepository<Rfq> Rfqs,
    IRepository<RfqLine> Lines,
    IRepository<RfqInvitation> Invitations,
    IRepository<RfqBid> Bids,
    IRepository<RfqBidLine> BidLines,
    IRepository<RfqAttachment> Attachments);

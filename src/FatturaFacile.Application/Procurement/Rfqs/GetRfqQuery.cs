// <copyright file="GetRfqQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Reads one request for quotation with its lines, attachments, invitations, bids and source requisitions.
/// </summary>
/// <param name="Id">The RFQ.</param>
public sealed record GetRfqQuery(Guid Id) : IQuery<RfqDto>;

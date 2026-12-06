// <copyright file="GetRfqPortalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Opens the RFQ bidding portal of an invited supplier with the token of its invitation. The first visit marks the invitation
/// viewed.
/// </summary>
/// <param name="Token">The invitation token.</param>
/// <param name="Locale">The language the supplier asked for, if any.</param>
public sealed record GetRfqPortalQuery(string? Token, string? Locale = null) : IQuery<RfqPortalDto>;

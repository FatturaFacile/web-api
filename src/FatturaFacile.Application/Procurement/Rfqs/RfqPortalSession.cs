// <copyright file="RfqPortalSession.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// What a valid portal token opens: the invitation, its RFQ and the buying tenant.
/// </summary>
/// <param name="Invitation">The invitation.</param>
/// <param name="Rfq">The RFQ.</param>
/// <param name="Tenant">The buying tenant.</param>
public sealed record RfqPortalSession(RfqInvitation Invitation, Rfq Rfq, Tenant Tenant);

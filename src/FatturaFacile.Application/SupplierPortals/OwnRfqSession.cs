// <copyright file="OwnRfqSession.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A signed-in supplier on one of its requests.</summary>
/// <param name="Identity">The supplier.</param>
/// <param name="Portal">The invitation, request and company.</param>
public sealed record OwnRfqSession(SupplierPortalIdentity Identity, RfqPortalSession Portal);

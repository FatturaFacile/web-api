// <copyright file="OwnOrderSession.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A supplier session opened on one of its purchase orders.</summary>
/// <param name="Identity">The session.</param>
/// <param name="Order">The order.</param>
public sealed record OwnOrderSession(SupplierPortalIdentity Identity, PurchaseOrder Order);

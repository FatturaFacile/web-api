// <copyright file="ComplianceOverrideInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The body of an override.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Scope">PURCHASE_ORDER, PAYMENT or BOTH.</param>
/// <param name="Reason">Why.</param>
/// <param name="ExpiresAt">When it ends.</param>
public sealed record ComplianceOverrideInput(Guid SupplierId, string Scope, string Reason, DateTimeOffset ExpiresAt);

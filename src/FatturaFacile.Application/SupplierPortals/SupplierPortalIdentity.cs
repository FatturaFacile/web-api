// <copyright file="SupplierPortalIdentity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The supplier behind a portal session; self-service handlers scope every read and write to it.</summary>
/// <param name="Supplier">The supplier.</param>
/// <param name="User">The portal user, if the session belongs to one.</param>
/// <param name="Token">The session token.</param>
public sealed record SupplierPortalIdentity(Supplier Supplier, SupplierPortalUser? User, PortalAccessToken Token);

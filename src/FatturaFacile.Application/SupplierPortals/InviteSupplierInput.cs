// <copyright file="InviteSupplierInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The body of an invitation.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="InvitationEmail">The address.</param>
/// <param name="Country">The country.</param>
public sealed record InviteSupplierInput(Guid SupplierId, string? InvitationEmail, string? Country);

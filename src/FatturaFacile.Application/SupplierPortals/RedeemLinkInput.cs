// <copyright file="RedeemLinkInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The body of a link redemption.</summary>
/// <param name="Token">The link token.</param>
public sealed record RedeemLinkInput(string? Token);

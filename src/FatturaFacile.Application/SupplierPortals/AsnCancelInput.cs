// <copyright file="AsnCancelInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Why a supplier cancels a notice.
/// </summary>
/// <param name="Reason">The reason, if given.</param>
public sealed record AsnCancelInput(
    string? Reason);

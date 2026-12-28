// <copyright file="PosGiftCardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The balance of a gift card.</summary>
/// <param name="Code">The card.</param>
/// <param name="Balance">The balance.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status.</param>
/// <param name="ExpiresAt">The expiry.</param>
public sealed record PosGiftCardDto(string Code, decimal Balance, string Currency, string Status, DateOnly? ExpiresAt);

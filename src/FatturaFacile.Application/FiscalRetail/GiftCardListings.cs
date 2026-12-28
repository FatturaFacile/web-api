// <copyright file="GiftCardListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FiscalRetail;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The grid columns of the gift cards.</summary>
public static class GiftCardListings
{
    /// <summary>Gets the columns of the card list.</summary>
    public static GridColumnMap<RetailGiftCard> Cards { get; } = new GridColumnMap<RetailGiftCard>()
        .Add("code", x => x.Code)
        .Add("type", x => x.Type)
        .Add("status", x => x.Status)
        .Add("balance", x => x.Balance)
        .Add("expires_at", x => x.ExpiresAt)
        .Add("created_at", x => x.CreatedAt);
}

// <copyright file="PosOrderDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A cart checked against its shift and priced by the server.</summary>
/// <param name="Session">The shift.</param>
/// <param name="Terminal">The till.</param>
/// <param name="Customer">The customer.</param>
/// <param name="DocumentType">The document asked for.</param>
/// <param name="PriceListId">The price list applied.</param>
/// <param name="Lines">The priced lines, not yet stored.</param>
public sealed record PosOrderDraft(PosSession Session, PosTerminal Terminal, Contact? Customer, string DocumentType, Guid? PriceListId, IReadOnlyList<PosOrderLine> Lines)
{
    /// <summary>Gets the total without VAT.</summary>
    public decimal SubtotalNet => Lines.Sum(l => l.NetAmount);

    /// <summary>Gets the VAT total.</summary>
    public decimal TotalVat => Lines.Sum(l => l.VatAmount);

    /// <summary>Gets the total with VAT.</summary>
    public decimal TotalGross => Lines.Sum(l => l.LineTotalGross);
}

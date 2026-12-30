// <copyright file="RetailReturn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>A return of goods of a till sale, settled in an open cash session.</summary>
public sealed class RetailReturn : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the till sale.</summary>
    public Guid PosSaleId { get; set; }

    /// <summary>Gets or sets the session that settled the return.</summary>
    public Guid PosSessionId { get; set; }

    /// <summary>Gets or sets the return document of the commercial document of the sale.</summary>
    public Guid? CommercialDocumentId { get; set; }

    /// <summary>Gets or sets the number.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets why the goods came back.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets how the value goes back.</summary>
    public string RefundMethod { get; set; } = RetailRefundMethods.Cash;

    /// <summary>Gets or sets the net total.</summary>
    public decimal TotalNet { get; set; }

    /// <summary>Gets or sets the tax total.</summary>
    public decimal TotalTax { get; set; }

    /// <summary>Gets or sets the gross total.</summary>
    public decimal TotalGross { get; set; }

    /// <summary>Gets or sets the cash handed back, rounded as the till rounds cash.</summary>
    public decimal CashRefunded { get; set; }

    /// <summary>Gets or sets the value refunded by another method.</summary>
    public decimal OtherRefunded { get; set; }

    /// <summary>Gets or sets the part given back to the gift cards the sale was paid with.</summary>
    public decimal GiftCardRefunded { get; set; }

    /// <summary>Gets or sets the code of the store credit issued.</summary>
    public string? StoreCreditCode { get; set; }

    /// <summary>Gets or sets who recorded the return.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

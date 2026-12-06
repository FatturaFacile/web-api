// <copyright file="PurchaseReturnDocumentTypeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class PurchaseReturnDocumentTypeTests
{
    [Fact]
    public void DefaultPrefix_OfAPurchaseReturnIsRtv() => Assert.Equal("RTV-", DocumentTypes.DefaultPrefix(DocumentTypes.PurchaseReturn));

    [Fact]
    public void PurchaseReturn_IsTheSeriesOfTheProcurementReturns() => Assert.Equal("purchase_return", DocumentTypes.PurchaseReturn);
}

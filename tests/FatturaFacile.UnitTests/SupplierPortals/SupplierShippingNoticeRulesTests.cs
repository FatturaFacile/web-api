// <copyright file="SupplierShippingNoticeRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Application.Wms.LoadUnits;

namespace FatturaFacile.UnitTests.SupplierPortals;

/// <summary>Unit tests of the shipping notice codes, input shape and label pages.</summary>
public sealed class SupplierShippingNoticeRulesTests
{
    /// <summary>Separators and the application identifier of a scan are removed.</summary>
    /// <param name="raw">The typed code.</param>
    [Theory]
    [InlineData("376123450000000016")]
    [InlineData("(00) 376123450000000016")]
    [InlineData("3761-2345 0000000016")]
    public void Sscc_IsNormalized(string raw)
    {
        var code = SupplierSscc.Normalize(raw);

        Assert.Equal("376123450000000016", code);
        Assert.True(SupplierSscc.IsValid(code));
    }

    /// <summary>A wrong check digit or length is refused.</summary>
    /// <param name="code">The code.</param>
    [Theory]
    [InlineData("376123450000000019")]
    [InlineData("12345")]
    [InlineData("")]
    public void Sscc_InvalidIsRefused(string code) => Assert.False(SupplierSscc.IsValid(code));

    /// <summary>The input needs a delivery note, a shipping day and positive lines.</summary>
    [Fact]
    public void Validator_RefusesAnIncompleteNotice()
    {
        var input = new AsnInput(
            Guid.NewGuid(),
            SupplierDdtNumber: null,
            SupplierDdtDate: null,
            ShipDate: null,
            ExpectedArrivalDate: null,
            CarrierName: null,
            TrackingNumber: null,
            PackagesCount: 0,
            GrossWeightKg: null,
            Notes: null,
            Lines: [new AsnLineInput(PurchaseOrderLineId: null, QuantityShipped: 0m, SupplierLotNumber: null, ProductionDate: null, LotExpiryDate: null, Notes: null)],
            LogisticUnits: [new AsnUnitInput(Sscc: null, "crate", GrossWeightKg: null, Lines: null)]);

        var result = new AsnInputValidator().Validate(input);

        Assert.False(result.IsValid);
        Assert.True(result.Errors.Count >= 6);
    }

    /// <summary>Every label becomes a page of the sheet.</summary>
    [Fact]
    public void Labels_WriteOnePagePerContent()
    {
        var pdf = System.Text.Encoding.Latin1.GetString(LabelPdfDocument.WritePages(["BT ET", "BT ET"]));

        Assert.StartsWith("%PDF-1.4", pdf, StringComparison.Ordinal);
        Assert.Contains("/Count 2", pdf, StringComparison.Ordinal);
    }
}

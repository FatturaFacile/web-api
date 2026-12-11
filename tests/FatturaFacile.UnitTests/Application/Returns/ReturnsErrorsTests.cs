// <copyright file="ReturnsErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class ReturnsErrorsTests
{
    [Fact]
    public void NotFoundErrors_CarryTheirCode()
    {
        Assert.Equal(ReturnsErrors.ReasonNotFound, ReturnsErrors.Reason().Code);
        Assert.Equal(ReturnsErrors.WarrantyNotFound, ReturnsErrors.Warranty().Code);
    }

    [Fact]
    public void FieldErrors_NameTheirFieldAndCode()
    {
        Assert.Equal(("code", "return_reason_duplicate", "broken"), (ReturnsErrors.DuplicateReason("broken").Field, ReturnsErrors.DuplicateReason("broken").Code, ReturnsErrors.DuplicateReason("broken").Parameters!["code"]));
        Assert.Equal(("status", ReturnsErrors.WarrantyVoidLocked), (ReturnsErrors.VoidLocked().Field, ReturnsErrors.VoidLocked().Code));
        Assert.Equal(("product_id", ReturnsErrors.WarrantyProductUnknown), (ReturnsErrors.ProductUnknown().Field, ReturnsErrors.ProductUnknown().Code));
        Assert.Equal(("contact_id", ReturnsErrors.CustomerUnknown), (ReturnsErrors.UnknownCustomer().Field, ReturnsErrors.UnknownCustomer().Code));
        Assert.Equal(("invoice_id", ReturnsErrors.InvoiceNotReturnable), (ReturnsErrors.InvoiceUnknown().Field, ReturnsErrors.InvoiceUnknown().Code));
        Assert.Equal(("ends_on", ReturnsErrors.WarrantyPeriodInvalid), (ReturnsErrors.PeriodInvalid().Field, ReturnsErrors.PeriodInvalid().Code));
        Assert.Equal(("serial_number", "SN-1"), (ReturnsErrors.SerialTaken("SN-1").Field, ReturnsErrors.SerialTaken("SN-1").Parameters!["serial"]));
    }
}

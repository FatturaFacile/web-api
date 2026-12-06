// <copyright file="OrderReferenceTextTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class OrderReferenceTextTests
{
    [Theory]
    [InlineData("po-2026/0001", "PO20260001")]
    [InlineData(" a b ", "AB")]
    [InlineData(null, "")]
    public void Normalize_KeepsUppercaseLettersAndDigits(string? value, string expected) => Assert.Equal(expected, OrderReferenceText.Normalize(value));

    [Theory]
    [InlineData("  Steel   BOLT ", "steel bolt")]
    [InlineData(null, "")]
    public void Description_CollapsesWhitespaceAndLowercases(string? value, string expected) => Assert.Equal(expected, OrderReferenceText.Description(value));
}

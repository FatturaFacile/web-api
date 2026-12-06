// <copyright file="QrBillReferenceTypesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.UnitTests.Domain.Banking;

public sealed class QrBillReferenceTypesTests
{
    [Fact]
    public void All_ListsTheThreeCodes() =>
        Assert.Equal(["QRR", "SCOR", "NON"], QrBillReferenceTypes.All);
}

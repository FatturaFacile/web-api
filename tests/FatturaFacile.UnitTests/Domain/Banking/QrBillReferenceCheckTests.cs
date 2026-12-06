// <copyright file="QrBillReferenceCheckTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.UnitTests.Domain.Banking;

public sealed class QrBillReferenceCheckTests
{
    [Fact]
    public void IsValid_IsTrueWithoutErrors()
    {
        Assert.True(new QrBillReferenceCheck(QrBillReferenceTypes.None, null, []).IsValid);
        Assert.False(new QrBillReferenceCheck(QrBillReferenceTypes.QrReference, "1", ["invalid_reference"]).IsValid);
    }
}

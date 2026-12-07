// <copyright file="DatevHeaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DatevHeaderTests
{
    [Fact]
    public void Header_KeepsItsValues()
    {
        var created = new DateTime(2027, 1, 15, 10, 0, 0, DateTimeKind.Utc);

        var header = new DatevHeader(1001, 7, 6, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), created, "EUR");

        Assert.Equal((1001, 7, 6), (header.ConsultantNumber, header.ClientNumber, header.AccountLength));
        Assert.Equal((new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), created, "EUR"), (header.From, header.To, header.Created, header.Currency));
    }
}

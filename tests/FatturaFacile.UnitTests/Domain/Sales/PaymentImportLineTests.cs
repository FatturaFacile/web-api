// <copyright file="PaymentImportLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class PaymentImportLineTests
{
    [Fact]
    public void New_StartsUnmatched()
    {
        var import = Guid.NewGuid();

        var line = new PaymentImportLine(import, "hash", 10m, "chf");

        Assert.Equal((import, "hash", 10m, "CHF"), (line.PaymentImportId, line.EntryHash, line.Amount, line.Currency));
        Assert.Equal(PaymentImportLine.StatusUnmatched, line.Status);
        Assert.False(line.IsMatched);
        Assert.Null(line.InvoiceId);
    }

    [Theory]
    [InlineData("", "CHF")]
    [InlineData("hash", " ")]
    public void New_RequiresAHashAndACurrency(string hash, string currency) =>
        Assert.Throws<ArgumentException>(() => new PaymentImportLine(Guid.NewGuid(), hash, 1m, currency));

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var tenant = Guid.NewGuid();
        var line = Created();

        line.AssignTenant(tenant);

        Assert.Equal(tenant, line.TenantId);
    }

    [Fact]
    public void SetDetails_StoresTheDescriptiveData()
    {
        var line = Created();

        line.SetDetails(new DateOnly(2026, 3, 1), " 123 ", " Invoice 1 ", " Acme ", 1.5m, "qr");

        Assert.Equal((new DateOnly(2026, 3, 1), "123", "Invoice 1", "Acme"), (line.BookingDate!.Value, line.Reference, line.RemittanceInfo, line.DebtorName));
        Assert.Equal((1.5m, "qr"), (line.FeeAmount, line.ReferenceType));
    }

    [Fact]
    public void SetDetails_RejectsANegativeFee() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Created().SetDetails(null, null, null, null, -1m, null));

    [Fact]
    public void Match_BooksTheCreditAndClearsTheNote()
    {
        var (invoice, payment) = (Guid.NewGuid(), Guid.NewGuid());
        var line = Created();
        line.SetNote("Currency mismatch");

        line.Match(invoice, payment);

        Assert.True(line.IsMatched);
        Assert.Equal((invoice, payment), (line.InvoiceId, line.PaymentId));
        Assert.Null(line.Note);
    }

    [Fact]
    public void SetNote_StoresAndClearsTheNote()
    {
        var line = Created();

        line.SetNote(" why ");
        Assert.Equal("why", line.Note);

        line.SetNote(null);
        Assert.Null(line.Note);
    }

    private static PaymentImportLine Created() => new(Guid.NewGuid(), "hash", 10m, "CHF");
}

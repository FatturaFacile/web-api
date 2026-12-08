// <copyright file="ItalianVatEntityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.UnitTests.Domain.ItalianVat;

public sealed class ItalianVatEntityTests
{
    private static readonly ItalianVatAmounts Amounts = new(100m, 22m, 22m, null, 122m, 40m, 8.8m, 13.2m, "other");

    [Fact]
    public void Section_NormalizesTheCodeAndChangesOnlyNameAndState()
    {
        var section = new ItalianVatSection("sales", " ven-x ", null);
        var tenant = Guid.CreateVersion7();
        section.AssignTenant(tenant);
        section.Revise(" Sales ", isActive: false);

        Assert.Equal(("VEN-X", "Sales", false, false), (section.Code, section.Name, section.IsActive, section.IsGoodsRegister));
        Assert.Equal(tenant, section.TenantId);
        Assert.True(new ItalianVatSection("third_party_goods", "MCT", null).IsGoodsRegister);
    }

    [Fact]
    public void Section_RejectsUnknownVocabularies()
    {
        Assert.Throws<ArgumentException>(() => new ItalianVatSection("x", "A", null));
        Assert.Throws<ArgumentException>(() => new ItalianVatSection("sales", "A", "x"));
        Assert.Throws<ArgumentException>(() => new ItalianVatSection("sales", " ", null));
    }

    [Fact]
    public void Entry_TakesTheProtocolAndLocksOnce()
    {
        var section = new ItalianVatSection("purchases", "ACQ", "ordinary");
        var entry = new ItalianVatRegisterEntry(section, new ItalianVatProtocol(section.Id, 3, new DateOnly(2026, 2, 1)), new ItalianVatDocumentDetails("ordinary"), Amounts);
        var print = Guid.CreateVersion7();

        Assert.Equal((section.Id, "purchases", 2026, 3, false), (entry.SectionId, entry.RegisterType, entry.Year, entry.ProtocolNumber, entry.IsLocked));
        Assert.Equal(Amounts, entry.ToAmounts());
        entry.AttachPrint(print);
        Assert.Equal((print, true), (entry.PrintId, entry.IsLocked));
        Assert.Throws<InvalidOperationException>(() => entry.AttachPrint(Guid.CreateVersion7()));
    }

    [Fact]
    public void Entry_RejectsAProtocolBelowOne()
    {
        var section = new ItalianVatSection("sales", "VEN", null);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ItalianVatRegisterEntry(section, new ItalianVatProtocol(section.Id, 0, new DateOnly(2026, 1, 1)), new ItalianVatDocumentDetails("ordinary"), Amounts));
    }

    [Fact]
    public void Amounts_ReversedNegatesOnlyTheMoney()
    {
        var reversed = Amounts.Reversed();

        Assert.Equal(new ItalianVatAmounts(-100m, 22m, -22m, null, -122m, 40m, -8.8m, -13.2m, "other"), reversed);
    }

    [Fact]
    public void Print_BuildsTheStampReference()
    {
        var section = new ItalianVatSection("sales", "VEN", null);
        var range = new ItalianVatPrintRange(2026, new DateOnly(2026, 1, 2), new DateOnly(2026, 3, 31), 1, 41, 41, 3, 4);
        var print = new ItalianVatRegisterPrint(section, range, new ItalianVatPrintTotals(10m, 2m, 1m, new string('a', 64)), DateTime.UnixEpoch, Guid.Empty);
        print.AssignTenant(Guid.Empty);

        Assert.Equal(("VEN/2026/3-4", section.Id, 41, 41, 4), (print.StampReference, print.SectionId, print.LastProtocol, print.EntriesCount, print.PageTo));
        Assert.Equal((10m, 2m, 1m, DateTime.UnixEpoch), (print.TotalTaxable, print.TotalVat, print.TotalDeductibleVat, print.PrintedAt));
    }

    [Fact]
    public void GoodsMovement_ValidatesTheTypeAndLocksOnce()
    {
        var protocol = new ItalianVatProtocol(Guid.CreateVersion7(), 1, new DateOnly(2026, 1, 5));
        var movement = new ItalianVatGoodsMovement(protocol, new ItalianVatGoodsDetails("sold", Guid.CreateVersion7(), "Bolts", 2m));
        movement.AttachPrint(Guid.CreateVersion7());

        Assert.Equal((2026, "pz", 0m), (movement.Year, movement.Unit, movement.Value));
        Assert.Throws<InvalidOperationException>(() => movement.AttachPrint(Guid.CreateVersion7()));
        Assert.Throws<ArgumentException>(() => new ItalianVatGoodsMovement(protocol, new ItalianVatGoodsDetails("x", Guid.CreateVersion7(), "Bolts", 2m)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ItalianVatGoodsMovement(protocol with { Number = 0 }, new ItalianVatGoodsDetails("sold", Guid.CreateVersion7(), "Bolts", 2m)));
    }

    [Fact]
    public void ProRata_KeepsTheProvisionalPercentageWhenClosedAndRefusesLaterChanges()
    {
        var rate = new ItalianVatProRataRate(2026);
        rate.Record(10m, 20m, 50, definitive: false);
        rate.Record(15m, 20m, 75, definitive: true);

        Assert.Equal((50, 75, true, 15m, 20m), (rate.ProvisionalPercentage, rate.DefinitivePercentage, rate.IsDefinitive, rate.DeductibleOperations, rate.TotalOperations));
        Assert.Throws<InvalidOperationException>(() => rate.Record(1m, 2m, 50, definitive: false));
    }

    [Fact]
    public void Corrispettivo_CloseSetsTheTotals()
    {
        var day = new DailyCorrispettivo(new DateOnly(2026, 2, 1), 22m, string.Empty);
        day.AssignTenant(Guid.Empty);
        day.Close(100m, 22m, 3, DateTime.UnixEpoch);

        Assert.Equal((100m, 22m, 122m, 3, DateTime.UnixEpoch), (day.TotalNet, day.TotalTax, day.TotalGross, day.DocumentCount, day.ClosedAt));
        Assert.Equal((100m, 22m, 122m, 0m, 0m), (day.SalesNet, day.SalesTax, day.SalesGross, day.VoidedGross, day.ReturnedGross));
        Assert.Equal(("none", "pending", null, null, null), (day.Gateway, day.GatewayStatus, day.GatewayReference, day.GatewayError, day.TransmissionKey));
        Assert.Throws<ArgumentNullException>(() => new DailyCorrispettivo(new DateOnly(2026, 2, 1), 22m, null!));
    }
}

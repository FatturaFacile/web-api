// <copyright file="ItalianVatPrintHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.Prints;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatPrintHandlerTests
{
    private readonly ItalianVatHarness _harness = new();

    private PrintItalianVatRegisterCommandHandler Print => new(
        _harness.Provider,
        _harness.Entries,
        _harness.Goods,
        _harness.Prints,
        _harness.Store,
        _harness.User.Object,
        _harness.Clock.Object,
        _harness.UnitOfWork.Object,
        _harness.Mapper);

    private VerifyItalianVatPrintQueryHandler Verify => new(_harness.Reader, _harness.Provider);

    [Fact]
    public async Task Print_NumbersPagesFixesTheHashAndLocksTheLines()
    {
        var section = _harness.AddSection();
        for (var protocol = 1; protocol <= 41; protocol++)
        {
            _ = _harness.AddEntry(section, protocol);
        }

        var print = await Print.Handle(Command(section.Id), CancellationToken.None);

        Assert.Equal((1, 41, 41, 1, 2), (print.FirstProtocol, print.LastProtocol, print.EntriesCount, print.PageFrom, print.PageTo));
        Assert.Equal((4100m, 902m, 0m, "VEN/2026/1-2"), (print.TotalTaxable, print.TotalVat, print.TotalDeductibleVat, print.StampReference));
        Assert.Equal((new DateOnly(2026, 2, 10), new DateOnly(2026, 3, 31), "2026-04-10T08:00:00+00:00"), (print.PeriodFrom, print.PeriodTo, print.PrintedAt));
        Assert.Equal((_harness.UserId, 64), (print.PrintedBy, print.ContentHash.Length));
        Assert.All(_harness.Entries.Items, e => Assert.Equal(print.Id, e.PrintId));

        var verification = await Verify.Handle(new VerifyItalianVatPrintQuery(print.Id), CancellationToken.None);

        Assert.Equal((true, print.ContentHash, print.ContentHash, 41, 41), (verification.Intact, verification.ExpectedHash, verification.ActualHash, verification.ExpectedCount, verification.ActualCount));
        _harness.Entries.Items[0].MarkDeleted(DateTime.UnixEpoch, null);
        Assert.False((await Verify.Handle(new VerifyItalianVatPrintQuery(print.Id), CancellationToken.None)).Intact);
        _harness.Entries.Items.RemoveAt(0);
        var removed = await Verify.Handle(new VerifyItalianVatPrintQuery(print.Id), CancellationToken.None);
        Assert.Equal((false, 40), (removed.Intact, removed.ActualCount));
        Assert.NotEqual(removed.ExpectedHash, removed.ActualHash);
    }

    [Fact]
    public async Task Print_ContinuesProtocolsAndPagesAfterThePreviousPrint()
    {
        var section = _harness.AddSection();
        _ = _harness.AddEntry(section, 1, new DateOnly(2026, 1, 10));
        _ = _harness.AddEntry(section, 2, new DateOnly(2026, 2, 10));
        var first = await Print.Handle(Command(section.Id, "2026-01-31"), CancellationToken.None);

        var second = await Print.Handle(Command(section.Id), CancellationToken.None);

        Assert.Equal((1, 1, 1), (first.EntriesCount, first.PageFrom, first.PageTo));
        Assert.Equal((2, 2, 2), (second.FirstProtocol, second.PageFrom, second.PageTo));
    }

    [Fact]
    public async Task Print_RefusesAGapInTheProtocols()
    {
        var section = _harness.AddSection();
        _ = _harness.AddEntry(section, 2);

        var refusal = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Print.Handle(Command(section.Id), CancellationToken.None));

        Assert.Equal((ItalianVatRefusals.ProtocolGap, 1, 2), (refusal.Code, refusal.Parameters!["expected"], refusal.Parameters["found"]));
        Assert.Empty(_harness.Prints.Items);
    }

    [Theory]
    [InlineData("2026-04-11", 2026)]
    [InlineData("2025-12-31", 2026)]
    public async Task Print_RefusesAFutureDateOrAnotherYear(string to, int year)
    {
        var refusal = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Print.Handle(Command(Guid.CreateVersion7(), to, year), CancellationToken.None));

        Assert.Equal(ItalianVatRefusals.PrintPeriodInvalid, refusal.Code);
    }

    [Fact]
    public async Task Print_RefusesAnEmptyRange()
    {
        var section = _harness.AddSection();

        var refusal = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Print.Handle(Command(section.Id, "2026-04-10"), CancellationToken.None));

        Assert.Equal(ItalianVatRefusals.NothingToPrint, refusal.Code);
    }

    [Fact]
    public async Task Print_CoversTheGoodsRegister()
    {
        var section = _harness.AddSection("third_party_goods", "MCT", kind: null);
        var movement = _harness.AddMovement(section, 1);

        var print = await Print.Handle(Command(section.Id), CancellationToken.None);
        var verification = await Verify.Handle(new VerifyItalianVatPrintQuery(print.Id), CancellationToken.None);

        Assert.Equal((10m, 0m, print.Id), (print.TotalTaxable, print.TotalVat, movement.PrintId));
        Assert.True(verification.Intact);
    }

    [Fact]
    public void ContentHash_WritesTheLaravelCanonicalJson()
    {
        var line = new ItalianVatPrintLine(1, new DateOnly(2026, 2, 3), "A/1", "Caffè \"x\"\\\n\t\r\b\f" + (char)1 + (char)0x2028, 100m, 22m, 22m, 0m) { Nature = string.Empty };
        var goods = new ItalianVatPrintLine(2, new DateOnly(2026, 2, 4), string.Empty, "received Bolts", 10m, 0m, 0m, 0m) { Quantity = 2.5m };

        var json = ItalianVatContentHash.Canonical([line, goods]);

        var u = (char)92 + "u";
        var expected = "[{\"protocol\":1,\"date\":\"2026-02-03\",\"document_number\":\"A/1\",\"description\":\"Caffè \\\"x\\\"\\\\\\n\\t\\r\\b\\f" + u + "0001" + u + "2028\","
            + "\"taxable\":\"100.00\",\"rate\":\"22.00\",\"vat\":\"22.00\",\"deductible_vat\":\"0.00\",\"nature\":\"\"},"
            + "{\"protocol\":2,\"date\":\"2026-02-04\",\"document_number\":\"\",\"description\":\"received Bolts\",\"taxable\":\"10.00\",\"rate\":\"0.00\",\"vat\":\"0.00\",\"deductible_vat\":\"0.00\",\"quantity\":\"2.500\"}]";
        Assert.Equal(expected, json);
        Assert.Equal(Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(expected))), ItalianVatContentHash.Compute([line, goods]));
        Assert.Equal("[]", ItalianVatContentHash.Canonical([]));
    }

    [Fact]
    public async Task List_FiltersAndOrdersByYearThenPage()
    {
        var section = _harness.AddSection();
        var other = _harness.AddSection("sales", "EXP");
        foreach (var (target, year, page) in new[] { (section, 2025, 1), (section, 2026, 3), (section, 2026, 1), (other, 2026, 2) })
        {
            var range = new ItalianVatPrintRange(year, new DateOnly(year, 1, 1), new DateOnly(year, 1, 31), page, page, 1, page, page);
            _harness.Prints.Items.Add(new ItalianVatRegisterPrint(target, range, new ItalianVatPrintTotals(0m, 0m, 0m, "h"), DateTime.UnixEpoch, null));
        }

        var handler = new ListItalianVatPrintsQueryHandler(_harness.Prints, _harness.Mapper);
        var all = await handler.Handle(new ListItalianVatPrintsQuery(), CancellationToken.None);
        var filtered = await handler.Handle(new ListItalianVatPrintsQuery(section.Id, 2026), CancellationToken.None);

        Assert.Equal([(2026, 1), (2026, 2), (2026, 3), (2025, 1)], all.Select(p => (p.Year, p.PageFrom)));
        Assert.Equal([1, 3], filtered.Select(p => p.PageFrom));
    }

    [Fact]
    public async Task Pdf_RendersTheLiveLinesInPagesOfForty()
    {
        var section = _harness.AddSection();
        for (var protocol = 1; protocol <= 42; protocol++)
        {
            _ = _harness.AddEntry(section, protocol);
        }

        var print = await Print.Handle(Command(section.Id), CancellationToken.None);
        _harness.Entries.Items[41].MarkDeleted(DateTime.UnixEpoch, null);
        ItalianVatPrintDocument? rendered = null;
        var renderer = new Mock<IItalianVatPrintRenderer>();
        renderer.Setup(r => r.RenderAsync(It.IsAny<ItalianVatPrintDocument>(), It.IsAny<CancellationToken>()))
            .Callback((ItalianVatPrintDocument document, CancellationToken _) => rendered = document)
            .ReturnsAsync([1, 2, 3]);
        var handler = new DownloadItalianVatPrintPdfQueryHandler(_harness.Reader, _harness.Provider, _harness.Tenants, _harness.TenantProvider.Object, renderer.Object);

        var file = await handler.Handle(new DownloadItalianVatPrintPdfQuery(print.Id), CancellationToken.None);

        Assert.Equal(("registro-iva-ven-2026-1.pdf", 3), (file.FileName, file.Content.Length));
        Assert.NotNull(rendered);
        Assert.Equal(("Rossi Srl", "VEN", print.Id), (rendered.CompanyName, rendered.Section.Code, rendered.Print.Id));
        Assert.Equal([40, 1], rendered.Pages.Select(p => p.Count));
        Assert.Null(rendered.VatNumber);
    }

    [Fact]
    public async Task VerifyAndPdf_RefuseAnUnknownPrint()
    {
        var refusal = await Assert.ThrowsAsync<EntityNotFoundException>(() => Verify.Handle(new VerifyItalianVatPrintQuery(Guid.CreateVersion7()), CancellationToken.None));

        Assert.Equal(ItalianVatRefusals.PrintNotFound, refusal.Code);
    }

    [Fact]
    public void Validators_CheckTheFields()
    {
        var missing = new PrintItalianVatRegisterCommandValidator().Validate(new PrintItalianVatRegisterCommand(Guid.Empty));
        var year = new PrintItalianVatRegisterCommandValidator().Validate(Command(Guid.Empty, "2026-01-01", 1999));
        var list = new ListItalianVatPrintsQueryValidator();

        Assert.Equal(["year", "period_to"], missing.Errors.Select(e => e.PropertyName));
        Assert.Equal("year", Assert.Single(year.Errors).PropertyName);
        Assert.False(list.Validate(new ListItalianVatPrintsQuery(Year: 2101)).IsValid);
        Assert.True(list.Validate(new ListItalianVatPrintsQuery()).IsValid);
    }

    private static PrintItalianVatRegisterCommand Command(Guid section, string to = "2026-03-31", int year = 2026) =>
        new(section) { Year = year, PeriodTo = DateOnly.Parse(to, System.Globalization.CultureInfo.InvariantCulture) };
}

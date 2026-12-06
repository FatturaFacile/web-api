// <copyright file="PaymentImportHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.PaymentImports;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.PaymentImports;

public sealed class PaymentImportHandlersTests
{
    private readonly PaymentImportsHarness _harness = new();

    [Fact]
    public async Task Import_BooksTheCreditsThatMatchAnOpenInvoice()
    {
        var invoice = _harness.Invoices.AddInvoice("INV-2026-0001", gross: 122m);
        var content = PaymentImportsHarness.Statement("Pay INV-2026-0001", extra: "<Chrgs><TtlChrgsAndTaxAmt>1.5</TtlChrgsAndTaxAmt></Chrgs>");

        var dto = await _harness.ImportHandler().Handle(new ImportPaymentsCommand("dir/statement.xml", content), CancellationToken.None);

        Assert.Equal(("statement.xml", "camt", 1, 1, 0, 1.5m), (dto.FileName, dto.Format, dto.TotalEntries, dto.MatchedEntries, dto.DuplicateEntries, dto.TotalFees));
        Assert.Equal(_harness.Invoices.UserId, dto.UserId);
        var line = Assert.Single(dto.Lines!);
        Assert.Equal(("matched", invoice.Id), (line.Status, line.InvoiceId));
        Assert.Equal(InvoiceStatuses.Paid, invoice.PaymentStatus);
    }

    [Fact]
    public async Task Import_KeepsAnUnmatchedCreditAndSkipsADuplicate()
    {
        var content = PaymentImportsHarness.Statement("nothing known");
        var handler = _harness.ImportHandler();

        var first = await handler.Handle(new ImportPaymentsCommand("a.xml", content), CancellationToken.None);
        var second = await handler.Handle(new ImportPaymentsCommand("a.xml", content), CancellationToken.None);

        Assert.Equal((0, 0), (first.MatchedEntries, first.DuplicateEntries));
        Assert.Equal("unmatched", Assert.Single(first.Lines!).Status);
        Assert.Equal((1, 0), (second.DuplicateEntries, second.Lines!.Count));
    }

    [Fact]
    public async Task Import_KeepsACreditTheInvoiceCannotTakeUnmatchedWithANote()
    {
        _harness.Invoices.AddInvoice("INV-2026-0001", gross: 50m);

        var dto = await _harness.ImportHandler().Handle(new ImportPaymentsCommand("a.xml", PaymentImportsHarness.Statement("INV-2026-0001", "122")), CancellationToken.None);

        Assert.Equal(0, dto.MatchedEntries);
        Assert.NotNull(Assert.Single(dto.Lines!).Note);
    }

    [Fact]
    public async Task Import_RefusesAFileThatIsNotAStatement()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.ImportHandler().Handle(new ImportPaymentsCommand("a.xml", "garbage"), CancellationToken.None));

        Assert.Equal(CamtCreditParser.InvalidFileCode, error.Code);
        Assert.Empty(_harness.Imports.Items);
    }

    [Fact]
    public async Task Import_RequiresACommand() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.ImportHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Match_BooksTheLineOnTheInvoiceAndCountsIt()
    {
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);
        var (paymentImport, line) = AddImportWithLine(122m);

        var dto = await _harness.MatchHandler().Handle(Match(paymentImport.Id, line.Id, invoice.Id), CancellationToken.None);

        Assert.Equal(("matched", invoice.Id), (dto.Status, dto.InvoiceId));
        Assert.Equal(1, paymentImport.MatchedEntries);
        Assert.Equal(InvoiceStatuses.Paid, invoice.PaymentStatus);
    }

    [Fact]
    public async Task Match_OfAnUnknownLineOrOfAnotherImportIsNotFound()
    {
        var invoice = _harness.Invoices.AddInvoice();
        var (paymentImport, line) = AddImportWithLine(10m);
        var handler = _harness.MatchHandler();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(Match(paymentImport.Id, Guid.NewGuid(), invoice.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(Match(Guid.NewGuid(), line.Id, invoice.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Match_OfAnUnknownInvoiceIsNotFound()
    {
        var (paymentImport, line) = AddImportWithLine(10m);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.MatchHandler().Handle(Match(paymentImport.Id, line.Id, Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Match_OfAnAlreadyMatchedLineIsRefused()
    {
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);
        var (paymentImport, line) = AddImportWithLine(10m);
        line.Match(invoice.Id, Guid.NewGuid());

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.MatchHandler().Handle(Match(paymentImport.Id, line.Id, invoice.Id), CancellationToken.None));

        Assert.Contains(MatchPaymentImportLineCommandHandler.LineField, error.Errors.Keys);
    }

    [Fact]
    public async Task Match_OfALineWhoseImportIsGoneIsNotFound()
    {
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);
        var (paymentImport, line) = AddImportWithLine(10m);
        _harness.Imports.Items.Remove(paymentImport);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.MatchHandler().Handle(Match(paymentImport.Id, line.Id, invoice.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Match_FailsTheRequestWhenThePaymentCannotBeRecorded()
    {
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);
        var (paymentImport, line) = AddImportWithLine(500m);

        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.MatchHandler().Handle(Match(paymentImport.Id, line.Id, invoice.Id), CancellationToken.None));
        Assert.False(line.IsMatched);
    }

    [Fact]
    public async Task Match_RequiresACommand() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.MatchHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Get_ReturnsTheImportWithItsLines()
    {
        var (paymentImport, _) = AddImportWithLine(10m);
        var handler = new GetPaymentImportQueryHandler(_harness.Imports, _harness.Assembler);

        var dto = await handler.Handle(new GetPaymentImportQuery(paymentImport.Id), CancellationToken.None);

        Assert.Equal(paymentImport.Id, dto.Id);
        Assert.Single(dto.Lines!);
    }

    [Fact]
    public async Task Get_OfAnUnknownImportIsNotFoundAndRequiresAQuery()
    {
        var handler = new GetPaymentImportQueryHandler(_harness.Imports, _harness.Assembler);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPaymentImportQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_ReturnsTheImportsNewestFirstWithoutLines()
    {
        var older = AddImportWithLine(1m).Import;
        older.StampCreated(SalesFixtures.Now.AddDays(-1), by: null);
        var newer = AddImportWithLine(1m).Import;
        newer.StampCreated(SalesFixtures.Now, by: null);
        var handler = new ListPaymentImportsQueryHandler(_harness.Imports, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());

        var result = await handler.Handle(new ListPaymentImportsQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal([newer.Id, older.Id], result.Page!.Items.Select(i => i.Id));
        Assert.All(result.Page.Items, i => Assert.Null(i.Lines));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Assembler_RequiresItsArguments()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Assembler.AssembleAsync(null!, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => _harness.Assembler.Map(null!));
    }

    private static MatchPaymentImportLineCommand Match(Guid importId, Guid lineId, Guid invoiceId) =>
        new(importId, lineId) { InvoiceId = new Optional<Guid?>(invoiceId) };

    private (PaymentImport Import, PaymentImportLine Line) AddImportWithLine(decimal amount)
    {
        var paymentImport = new PaymentImport("a.xml", userId: null);
        paymentImport.StampCreated(SalesFixtures.Now, by: null);
        _harness.Imports.Items.Add(paymentImport);
        var line = new PaymentImportLine(paymentImport.Id, "hash-" + Guid.NewGuid().ToString("N"), amount, "EUR");
        line.StampCreated(SalesFixtures.Now, by: null);
        _harness.Lines.Items.Add(line);
        return (paymentImport, line);
    }
}

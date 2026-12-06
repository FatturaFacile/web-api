// <copyright file="NumberingSeriesHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.NumberingSeries;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.NumberingSeries;

public sealed class NumberingSeriesHandlersTests
{
    private readonly InMemoryRepository<DocumentSequence> _series = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Guid _tenantId = Guid.NewGuid();

    public NumberingSeriesHandlersTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(_tenantId);
    }

    [Fact]
    public async Task Create_UsesTheDefaultsWhenOnlyTheRequiredFieldsAreSent()
    {
        var dto = await CreateHandler().Handle(
            new CreateNumberingSeriesCommand { DocumentType = Set<string?>(DocumentTypes.Quote), FiscalYear = Set<int?>(2026) },
            CancellationToken.None);

        var series = Assert.Single(_series.Added);
        Assert.Equal(_tenantId, series.TenantId);
        Assert.Equal(("QT-", 4, 0, 1, false), (dto.Prefix, dto.Padding, dto.LastNumber, dto.NextNumber, dto.InUse));
        Assert.Equal("QT-2026-0001", dto.NextDocumentNumber);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_AppliesThePrefixThePaddingAndTheFirstNumber()
    {
        var dto = await CreateHandler().Handle(
            new CreateNumberingSeriesCommand
            {
                DocumentType = Set<string?>(DocumentTypes.Invoice),
                FiscalYear = Set<int?>(2027),
                Prefix = Set<string?>("FT/"),
                Padding = Set<int?>(6),
                NextNumber = Set<int?>(250),
            },
            CancellationToken.None);

        Assert.Equal(("FT/", 6, 249, 250), (dto.Prefix, dto.Padding, dto.LastNumber, dto.NextNumber));
        Assert.Equal("FT/2027-000250", dto.NextDocumentNumber);
    }

    [Fact]
    public async Task Create_TreatsABlankPrefixAsMissing()
    {
        var dto = await CreateHandler().Handle(
            new CreateNumberingSeriesCommand { DocumentType = Set<string?>(DocumentTypes.Invoice), FiscalYear = Set<int?>(2026), Prefix = Set<string?>(" ") },
            CancellationToken.None);

        Assert.Equal("INV-", dto.Prefix);
    }

    [Fact]
    public async Task Create_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Update_ChangesAnUnusedSeries()
    {
        var series = AddSeries(lastNumber: 0);

        var dto = await UpdateHandler().Handle(
            new UpdateNumberingSeriesCommand(series.Id) { Prefix = Set<string?>("X-"), Padding = Set<int?>(5), NextNumber = Set<int?>(40) },
            CancellationToken.None);

        Assert.Equal(("X-", 5, 39, 40), (dto.Prefix, dto.Padding, dto.LastNumber, dto.NextNumber));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_WithTheStoredValuesChangesNothing_EvenWhenTheSeriesIsInUse()
    {
        var series = AddSeries(lastNumber: 5);

        var dto = await UpdateHandler().Handle(
            new UpdateNumberingSeriesCommand(series.Id) { Prefix = Set<string?>("INV-"), Padding = Set<int?>(4), NextNumber = Set<int?>(6) },
            CancellationToken.None);
        var untouched = await UpdateHandler().Handle(new UpdateNumberingSeriesCommand(series.Id), CancellationToken.None);

        Assert.Equal(5, dto.LastNumber);
        Assert.Equal(5, untouched.LastNumber);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("prefix")]
    [InlineData("padding")]
    [InlineData("next")]
    public async Task Update_RefusesToChangeASeriesThatIsInUse(string field)
    {
        var series = AddSeries(lastNumber: 5);
        var command = field switch
        {
            "prefix" => new UpdateNumberingSeriesCommand(series.Id) { Prefix = Set<string?>("Z-") },
            "padding" => new UpdateNumberingSeriesCommand(series.Id) { Padding = Set<int?>(8) },
            _ => new UpdateNumberingSeriesCommand(series.Id) { NextNumber = Set<int?>(2) },
        };

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => UpdateHandler().Handle(command, CancellationToken.None));

        Assert.Equal("numbering_series_in_use", error.Code);
        Assert.Equal(5, series.LastNumber);
    }

    [Fact]
    public async Task Update_MovesTheNextNumberForwardOnASeriesInUse()
    {
        var series = AddSeries(lastNumber: 5);

        var dto = await UpdateHandler().Handle(new UpdateNumberingSeriesCommand(series.Id) { NextNumber = Set<int?>(99) }, CancellationToken.None);

        Assert.Equal((98, 99), (dto.LastNumber, dto.NextNumber));
    }

    [Fact]
    public async Task Update_UnknownSeries_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => UpdateHandler().Handle(new UpdateNumberingSeriesCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Update_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => UpdateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task List_FiltersByTypeAndYearNewestYearFirst()
    {
        var old = AddSeries(DocumentTypes.Invoice, 2025, 3);
        var current = AddSeries(DocumentTypes.Invoice, 2026, 0);
        var quote = AddSeries(DocumentTypes.Quote, 2026, 0);
        var handler = new ListNumberingSeriesQueryHandler(_series, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());

        var all = await handler.Handle(new ListNumberingSeriesQuery(GridRequest.Default), CancellationToken.None);
        var byType = await handler.Handle(new ListNumberingSeriesQuery(GridRequest.Default, " invoice "), CancellationToken.None);
        var byYear = await handler.Handle(new ListNumberingSeriesQuery(GridRequest.Default, FiscalYear: "2026"), CancellationToken.None);
        var blank = await handler.Handle(new ListNumberingSeriesQuery(GridRequest.Default, " ", " "), CancellationToken.None);

        Assert.Equal([current.Id, quote.Id, old.Id], all.Page!.Items.Select(s => s.Id));
        Assert.Equal([current.Id, old.Id], byType.Page!.Items.Select(s => s.Id));
        Assert.Equal([current.Id, quote.Id], byYear.Page!.Items.Select(s => s.Id));
        Assert.Equal(3, blank.Page!.Total);
        Assert.True(all.Page.Items.Single(s => s.Id == old.Id).InUse);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_AnswersTheColumnValuesWithoutPaging()
    {
        _ = AddSeries();
        var handler = new ListNumberingSeriesQueryHandler(_series, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());

        var result = await handler.Handle(new ListNumberingSeriesQuery(GridRequest.Parse([new("grid_values", ["document_type"])])), CancellationToken.None);

        Assert.Null(result.Page);
    }

    [Fact]
    public async Task DocumentTypes_ListsTheNumberedTypesWithTheirDefaultPrefix()
    {
        var handler = new ListNumberingDocumentTypesQueryHandler();

        var types = await handler.Handle(new ListNumberingDocumentTypesQuery(), CancellationToken.None);

        Assert.Equal(DocumentTypes.Numbered.Count, types.Count);
        Assert.Contains(new NumberingSeriesDocumentTypeDto("invoice", "INV-"), types);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private DocumentSequence AddSeries(string type = DocumentTypes.Invoice, int year = 2026, int lastNumber = 0)
    {
        var series = new DocumentSequence(type, year, "INV-", 4);
        series.AssignTenant(_tenantId);
        series.StartAt(lastNumber + 1);
        _series.Items.Add(series);
        return series;
    }

    private CreateNumberingSeriesCommandHandler CreateHandler() => new(_series, _tenants.Object, _unitOfWork.Object, TestMapper.Create());

    private UpdateNumberingSeriesCommandHandler UpdateHandler() => new(_series, _unitOfWork.Object, TestMapper.Create());
}
